using System.Data;
using System.Security.Cryptography;
using Application.Contracts;
using Application.Dtos.Clinical;
using Application.Features.Clinical;
using Domain.Entities.PatientCare;
using Domain.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using static Application.Features.Clinical.ClinicalFeatureSupport;

namespace Application.Features.ClinicFeatures.Commands;

public sealed record PatientIntakeBody(string GivenName, string FamilyName, DateOnly? DateOfBirth, string? PhoneNumber);
public sealed record IssuePatientAccountInvitationBody(string AccountId);
public sealed record RedeemPatientAccountInvitationBody(string Code);
public sealed record CreateClinicianBody(string DisplayName, string? RegistrationNumber, string? Specialty, string AccountId);
public sealed record OpenMedicalRecordCommand(string ActorAccountId, PatientIntakeBody Body) : IRequest<IntakeDto>;
public sealed record IssuePatientAccountInvitationCommand(int PatientId, string ActorAccountId, IssuePatientAccountInvitationBody Body)
    : IRequest<PatientAccountInvitationDto>;
public sealed record RedeemPatientAccountInvitationCommand(string ActorAccountId, RedeemPatientAccountInvitationBody Body) : IRequest;
public sealed record CreateClinicianCommand(CreateClinicianBody Body) : IRequest<ClinicalCreatedDto>;

public sealed class OpenMedicalRecordCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<OpenMedicalRecordCommand, IntakeDto>
{
    public async Task<IntakeDto> Handle(OpenMedicalRecordCommand request, CancellationToken ct)
    {
        var body = request.Body;
        var now = DateTimeOffset.UtcNow;
        if (body.DateOfBirth > DateOnly.FromDateTime(now.UtcDateTime))
            throw new BadRequestException("تاریخ تولد نمی‌تواند در آینده باشد.");

        var patient = new Patient
        {
            GivenName = Required(body.GivenName, 100, "نام"), FamilyName = Required(body.FamilyName, 100, "نام خانوادگی"),
            DateOfBirth = body.DateOfBirth, PhoneNumber = Optional(body.PhoneNumber, 32, "تلفن"), Created = now.UtcDateTime
        };
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(ct);
        await unitOfWork.Repository<Patient>().AddAsync(patient, ct);
        await unitOfWork.Save(ct);
        var record = await unitOfWork.Repository<MedicalRecord>().AddAsync(new()
        {
            PatientId = patient.Id, RecordNumber = $"MR-{Guid.NewGuid():N}", OpenedAt = now, Created = now.UtcDateTime
        }, ct);
        await unitOfWork.Save(ct);
        unitOfWork.Audit(record.Id, request.ActorAccountId, RecordAccessAction.Create);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
        return new(patient.Id, record.Id);
    }
}

public sealed class IssuePatientAccountInvitationCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<IssuePatientAccountInvitationCommand, PatientAccountInvitationDto>
{
    public async Task<PatientAccountInvitationDto> Handle(IssuePatientAccountInvitationCommand request, CancellationToken ct)
    {
        var subject = request.Body.AccountId;
        if (!ClinicalAccountId.IsValid(subject)) throw new BadRequestException("شناسهٔ حساب معتبر نیست.");

        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var patient = await unitOfWork.Context.Set<Patient>().SingleOrDefaultAsync(x => x.Id == request.PatientId && !x.IsDelete, ct)
            ?? throw new NotFoundException("بیمار پیدا نشد.");
        var record = await unitOfWork.Active<MedicalRecord>().SingleOrDefaultAsync(x => x.PatientId == patient.Id && x.ClosedAt == null, ct)
            ?? throw new NotFoundException("پروندهٔ باز پیدا نشد.");
        if (patient.AccountId is not null || await unitOfWork.Context.Set<Patient>().AnyAsync(x => x.AccountId == subject, ct))
            throw new BadRequestException("این اتصال امکان‌پذیر نیست؛ بازیابی حساب باید جداگانه بررسی شود.");

        // The clinic must verify the patient's identity and intended subject before issuing the code.
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(15);
        var secret = RandomNumberGenerator.GetBytes(32);
        patient.SetAccountLinkInvitation(subject, Convert.ToHexString(SHA256.HashData(secret)), expiresAt);
        patient.LastModified = now.UtcDateTime;
        unitOfWork.Audit(record.Id, request.ActorAccountId, RecordAccessAction.IssueAccountInvitation);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
        return new(Convert.ToHexString(secret), expiresAt);
    }
}

public sealed class RedeemPatientAccountInvitationCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<RedeemPatientAccountInvitationCommand>
{
    public async Task Handle(RedeemPatientAccountInvitationCommand request, CancellationToken ct)
    {
        var code = request.Body.Code;
        var subject = request.ActorAccountId;
        if (code is not { Length: 64 } || !code.All(char.IsAsciiHexDigit) || !ClinicalAccountId.IsValid(subject))
            throw InvalidInvitation();

        var hash = Convert.ToHexString(SHA256.HashData(Convert.FromHexString(code)));
        await using var transaction = await unitOfWork.Context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);
        var now = DateTimeOffset.UtcNow;
        var patient = await unitOfWork.Context.Set<Patient>().SingleOrDefaultAsync(x => !x.IsDelete && x.AccountId == null
            && x.AccountLinkHash == hash && x.AccountLinkSubject == subject && x.AccountLinkExpiresAt > now, ct)
            ?? throw InvalidInvitation();
        var record = await unitOfWork.Active<MedicalRecord>().SingleOrDefaultAsync(x => x.PatientId == patient.Id && x.ClosedAt == null, ct)
            ?? throw InvalidInvitation();
        if (await unitOfWork.Context.Set<Patient>().AnyAsync(x => x.AccountId == subject, ct)) throw InvalidInvitation();

        patient.LinkVerifiedAccount(subject);
        patient.LastModified = now.UtcDateTime;
        unitOfWork.Audit(record.Id, subject, RecordAccessAction.LinkAccount);
        await unitOfWork.Save(ct);
        await transaction.CommitAsync(ct);
    }

    private static BadRequestException InvalidInvitation() => new("دعوت‌نامه معتبر نیست یا منقضی شده است.");
}

public sealed class CreateClinicianCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateClinicianCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(CreateClinicianCommand request, CancellationToken ct)
    {
        var body = request.Body;
        if (!ClinicalAccountId.IsValid(body.AccountId)) throw new BadRequestException("شناسهٔ حساب پزشک معتبر نیست.");
        if (await unitOfWork.Context.Set<Clinician>().AnyAsync(x => x.AccountId == body.AccountId, ct))
            throw new BadRequestException("این حساب قبلاً به پزشک متصل شده است.");
        var clinician = new Clinician
        {
            DisplayName = Required(body.DisplayName, 200, "نام پزشک"),
            ProfessionalRegistrationNumber = Optional(body.RegistrationNumber, 64, "شماره نظام پزشکی"),
            Specialty = Optional(body.Specialty, 150, "تخصص"), Created = DateTime.UtcNow
        };
        clinician.LinkVerifiedAccount(body.AccountId);
        await unitOfWork.Repository<Clinician>().AddAsync(clinician, ct);
        await unitOfWork.Save(ct);
        return new(clinician.Id);
    }
}
