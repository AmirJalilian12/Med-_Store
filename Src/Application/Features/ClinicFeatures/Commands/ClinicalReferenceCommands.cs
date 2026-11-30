using Application.Contracts;
using Application.Dtos.Clinical;
using Domain.Entities.ClinicalReference;
using MediatR;
using static Application.Features.Clinical.ClinicalFeatureSupport;

namespace Application.Features.ClinicFeatures.Commands;

public sealed record TerminologyBody(string Name, string? TerminologySystem, string? TerminologyCode);
public sealed record MedicationBody(string GenericName, string? BrandName, string? DosageForm, string? Strength);
public sealed record CreateConditionDefinitionCommand(TerminologyBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record CreateProcedureDefinitionCommand(TerminologyBody Body) : IRequest<ClinicalCreatedDto>;
public sealed record CreateMedicationCommand(MedicationBody Body) : IRequest<ClinicalCreatedDto>;

public sealed class CreateConditionDefinitionCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateConditionDefinitionCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(CreateConditionDefinitionCommand request, CancellationToken ct)
    {
        var body = request.Body;
        var entity = await unitOfWork.Repository<ConditionDefinition>().AddAsync(new()
        {
            Name = Required(body.Name, 200, "نام بیماری"), TerminologySystem = Optional(body.TerminologySystem, 100, "استاندارد"),
            TerminologyCode = Optional(body.TerminologyCode, 100, "کد"), Created = DateTime.UtcNow
        }, ct);
        await unitOfWork.Save(ct);
        return new(entity.Id);
    }
}

public sealed class CreateProcedureDefinitionCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateProcedureDefinitionCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(CreateProcedureDefinitionCommand request, CancellationToken ct)
    {
        var body = request.Body;
        var entity = await unitOfWork.Repository<ProcedureDefinition>().AddAsync(new()
        {
            Name = Required(body.Name, 200, "نام عمل"), TerminologySystem = Optional(body.TerminologySystem, 100, "استاندارد"),
            TerminologyCode = Optional(body.TerminologyCode, 100, "کد"), Created = DateTime.UtcNow
        }, ct);
        await unitOfWork.Save(ct);
        return new(entity.Id);
    }
}

public sealed class CreateMedicationCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<CreateMedicationCommand, ClinicalCreatedDto>
{
    public async Task<ClinicalCreatedDto> Handle(CreateMedicationCommand request, CancellationToken ct)
    {
        var body = request.Body;
        var entity = await unitOfWork.Repository<Medication>().AddAsync(new()
        {
            GenericName = Required(body.GenericName, 200, "نام ژنریک"), BrandName = Optional(body.BrandName, 200, "نام تجاری"),
            DosageForm = Optional(body.DosageForm, 100, "شکل دارو"), Strength = Optional(body.Strength, 100, "غلظت"),
            Created = DateTime.UtcNow
        }, ct);
        await unitOfWork.Save(ct);
        return new(entity.Id);
    }
}
