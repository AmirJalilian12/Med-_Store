using Application.Features.ClinicFeatures.Commands;
using Application.Features.EducationFeatures.Queries;
using Application.Features.PatientPortalFeatures.Queries;
using Application.Wrappers;
using Domain.Entities.ClinicalReference;
using Domain.Entities.Education;
using Domain.Entities.PatientCare;
using Domain.Exceptions;
using Infrastructure.Persistence.Context;
using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Xunit;

namespace Clinical.Tests;

public sealed class ClinicalWorkflowTests
{
    [Fact]
    public async Task InvitationBindsTheCodeToOneAccountAndCanBeRedeemedOnce()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var intake = await OpenRecord(work);
        var issue = new IssuePatientAccountInvitationCommandHandler(work);
        var redeem = new RedeemPatientAccountInvitationCommandHandler(work);
        var command = new IssuePatientAccountInvitationCommand(intake.PatientId, "linker", new("patient-A"));

        var revoked = await issue.Handle(command, default);
        var current = await issue.Handle(command, default);
        var patient = await db.Patients.SingleAsync();
        Assert.Null(patient.AccountId);
        Assert.NotNull(patient.AccountLinkHash);
        Assert.NotEqual(current.Code, patient.AccountLinkHash);

        await Assert.ThrowsAsync<BadRequestException>(() => redeem.Handle(new("patient-A", new(revoked.Code)), default));
        await Assert.ThrowsAsync<BadRequestException>(() => redeem.Handle(new("patient-a", new(current.Code)), default));
        await redeem.Handle(new("patient-A", new(current.Code)), default);
        await Assert.ThrowsAsync<BadRequestException>(() => redeem.Handle(new("patient-A", new(current.Code)), default));

        Assert.Equal("patient-A", patient.AccountId);
        Assert.Null(patient.AccountLinkHash);
        Assert.Null(patient.AccountLinkSubject);
        Assert.Null(patient.AccountLinkExpiresAt);
        Assert.Equal(2, await db.MedicalRecordAccessEvents.CountAsync(x => x.Action == RecordAccessAction.IssueAccountInvitation));
        Assert.Equal(1, await db.MedicalRecordAccessEvents.CountAsync(x => x.Action == RecordAccessAction.LinkAccount));
    }

    [Fact]
    public async Task ExpiredInvitationCannotLinkAnAccount()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var intake = await OpenRecord(work);
        var issued = await new IssuePatientAccountInvitationCommandHandler(work)
            .Handle(new(intake.PatientId, "linker", new("patient-A")), default);
        var patient = await db.Patients.SingleAsync();
        patient.SetAccountLinkInvitation("patient-A", patient.AccountLinkHash!, DateTimeOffset.UtcNow.AddSeconds(-1));
        await db.SaveChangesAsync();

        var redeem = new RedeemPatientAccountInvitationCommandHandler(work);
        await Assert.ThrowsAsync<BadRequestException>(() => redeem.Handle(new("patient-A", new(issued.Code)), default));
        Assert.Null(patient.AccountId);
    }

    [Fact]
    public async Task AppointmentsUseTheLinkedAccountAndApplyStablePagination()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var intake = await OpenRecord(work, "patient-A");
        var other = await OpenRecord(work, "patient-a");
        var clinician = AddClinician(db, "clinician-A");
        var startsAt = DateTimeOffset.UtcNow.AddDays(1);
        await db.SaveChangesAsync();

        Appointment AppointmentFor(int patientId) => new()
        {
            PatientId = patientId, ClinicianId = clinician.Id, Mode = VisitMode.InPerson,
            ScheduledStartsAt = startsAt, ScheduledEndsAt = startsAt.AddHours(1), Status = AppointmentStatus.Confirmed
        };
        var mine = Enumerable.Range(0, 51).Select(_ => AppointmentFor(intake.PatientId)).ToArray();
        db.AddRange(mine);
        db.Add(AppointmentFor(other.PatientId));
        await db.SaveChangesAsync();

        var handler = new GetMyAppointmentsQueryHandler(work);
        var defaultPage = await handler.Handle(new("patient-A", new()), default);
        Assert.Equal(12, defaultPage.PageSize);
        Assert.Equal(51, defaultPage.Count);
        Assert.Equal(12, defaultPage.Result.Count());
        var secondPage = await handler.Handle(new("patient-A", new() { PageIndex = 2, PageSize = 500, TypeSort = TypeSort.Asc }), default);
        Assert.Equal(50, secondPage.PageSize);
        Assert.Equal(mine.Max(x => x.Id), Assert.Single(secondPage.Result).Id);
        Assert.Empty((await handler.Handle(new("patient-A", new() { PageIndex = int.MaxValue, PageSize = 50 }), default)).Result);
        await Assert.ThrowsAsync<NotFoundException>(() => handler.Handle(new("unlinked", new()), default));
    }

    [Fact]
    public async Task TreatmentIsVisibleOnlyToThePatientAfterSharingAndHiddenAfterRevocation()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var intake = await OpenRecord(work, "patient-A");
        await OpenRecord(work, "patient-B");
        var clinician = AddClinician(db, "clinician-A");
        AddClinician(db, "clinician-B");
        var medication = new Medication { GenericName = "Test medication" };
        var procedure = new ProcedureDefinition { Name = "Test procedure" };
        db.AddRange(medication, procedure);
        await db.SaveChangesAsync();
        var now = DateTimeOffset.UtcNow;
        var encounter = new CareEncounter
        {
            MedicalRecordId = intake.MedicalRecordId, ClinicianId = clinician.Id, Mode = VisitMode.InPerson,
            StartedAt = now.AddMinutes(-5), EndedAt = now, Status = EncounterStatus.Completed
        };
        var surgery = new SurgicalCase
        {
            MedicalRecordId = intake.MedicalRecordId, ProcedureDefinitionId = procedure.Id, SurgeonId = clinician.Id,
            ScheduledAt = now.AddDays(1)
        };
        db.AddRange(encounter, surgery);
        await db.SaveChangesAsync();

        var prescription = await new IssuePrescriptionCommandHandler(work).Handle(new("clinician-A", encounter.Id,
            new([new(medication.Id, null, null, null, null, null, null, "Test directions")])), default);
        var instruction = await new IssueInstructionCommandHandler(work).Handle(new("clinician-A", surgery.Id,
            new(PerioperativeStage.BeforeSurgery, "Test title", "Test instructions")), default);
        var sharePrescription = new SetPrescriptionSharingCommandHandler(work);
        var shareInstruction = new SetInstructionSharingCommandHandler(work);
        var prescriptions = new GetMyPrescriptionsQueryHandler(work);
        var instructions = new GetMyCareInstructionsQueryHandler(work);

        Assert.Empty((await prescriptions.Handle(new("patient-A", new()), default)).Result);
        Assert.Empty((await instructions.Handle(new("patient-A", new()), default)).Result);
        await Assert.ThrowsAsync<NotFoundException>(() => sharePrescription.Handle(new("clinician-B", prescription.Id, true), default));
        await Assert.ThrowsAsync<NotFoundException>(() => shareInstruction.Handle(new("clinician-B", instruction.Id, true), default));

        await sharePrescription.Handle(new("clinician-A", prescription.Id, true), default);
        await shareInstruction.Handle(new("clinician-A", instruction.Id, true), default);
        var shared = Assert.Single((await prescriptions.Handle(new("patient-A", new()), default)).Result);
        Assert.Equal(prescription.Id, shared.Id);
        Assert.Equal(medication.GenericName, Assert.Single(shared.Items).MedicationName);
        Assert.Equal(instruction.Id, Assert.Single((await instructions.Handle(new("patient-A", new()), default)).Result).Id);
        Assert.Empty((await prescriptions.Handle(new("patient-B", new()), default)).Result);
        Assert.Empty((await instructions.Handle(new("patient-B", new()), default)).Result);

        await sharePrescription.Handle(new("clinician-A", prescription.Id, false), default);
        await shareInstruction.Handle(new("clinician-A", instruction.Id, false), default);
        Assert.Empty((await prescriptions.Handle(new("patient-A", new()), default)).Result);
        Assert.Empty((await instructions.Handle(new("patient-A", new()), default)).Result);
        Assert.Equal(2, await db.MedicalRecordAccessEvents.CountAsync(e => e.Action == RecordAccessAction.StopSharing));
    }

    [Fact]
    public async Task EducationUsesOnlyTheCurrentApprovedPublishedRevision()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var topic = new EducationTopic { Slug = "test-topic", Title = "Test topic" };
        db.Add(topic);
        await db.SaveChangesAsync();
        var article = new EducationalArticle { TopicId = topic.Id, Slug = "test-article", Kind = EducationKind.General };
        db.Add(article);
        await db.SaveChangesAsync();
        var now = DateTimeOffset.UtcNow;
        var published = new EducationalArticleRevision
        {
            ArticleId = article.Id, VersionNumber = 1, Title = "Published", Summary = "Public summary",
            ReviewStatus = EducationReviewStatus.Approved, ReviewedAt = now.AddHours(-2), PublishedAt = now.AddHours(-1)
        };
        var draft = new EducationalArticleRevision { ArticleId = article.Id, VersionNumber = 2, Title = "Draft", Summary = "Draft summary" };
        db.AddRange(published, draft);
        await db.SaveChangesAsync();
        article.PublishedRevisionId = published.Id;
        await db.SaveChangesAsync();

        var list = new GetEducationArticlesQueryHandler(work);
        var detail = new GetEducationArticleQueryHandler(work);
        Assert.Equal("Published", Assert.Single((await list.Handle(new(), default)).Result).Title);
        Assert.Equal("Published", (await detail.Handle(new("fa", article.Slug), default)).Article.Title);
        article.PublishedRevisionId = draft.Id;
        await db.SaveChangesAsync();
        Assert.Empty((await list.Handle(new(), default)).Result);
        await Assert.ThrowsAsync<NotFoundException>(() => detail.Handle(new("fa", article.Slug), default));
    }

    [Fact]
    public void SqlServerMigrationMatchesTheCurrentModelAndGeneratesAnAdditiveScript()
    {
        using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=ClinicalOfflineCheck;Integrated Security=True;").Options);
        Assert.Contains("20261130193857_AddClinicalDomain", db.Database.GetMigrations());
        Assert.False(db.Database.HasPendingModelChanges());
        var sql = db.GetService<IMigrator>().GenerateScript("20261129185625_update entities", "AddClinicalDomain",
            MigrationsSqlGenerationOptions.Idempotent);
        Assert.Contains("CREATE TABLE [Patients]", sql);
        Assert.Contains("CREATE TABLE [EducationalArticles]", sql);
        Assert.DoesNotContain("ALTER TABLE [Products]", sql);
    }

    private static ApplicationDbContext CreateDatabase() => new(new DbContextOptionsBuilder<ApplicationDbContext>()
        .UseInMemoryDatabase(Guid.NewGuid().ToString())
        // These tests cover handler behavior, not SQL constraints or transaction isolation.
        .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
        .Options);

    private static async Task<Application.Dtos.Clinical.IntakeDto> OpenRecord(UnitOfWork work, string? account = null)
    {
        var result = await new OpenMedicalRecordCommandHandler(work).Handle(new("scheduler", new("Test", "Patient", null, null)), default);
        if (account is not null)
        {
            var patient = await work.Context.Set<Patient>().SingleAsync(x => x.Id == result.PatientId);
            patient.LinkVerifiedAccount(account);
            await work.Save(default);
        }
        return result;
    }

    private static Clinician AddClinician(ApplicationDbContext db, string account)
    {
        var clinician = new Clinician { DisplayName = "Test clinician" };
        clinician.LinkVerifiedAccount(account);
        db.Add(clinician);
        return clinician;
    }
}
