using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddClinicalDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clinicians",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ProfessionalRegistrationNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true),
                    Specialty = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, collation: "Latin1_General_100_BIN2"),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clinicians", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ConditionDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TerminologySystem = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TerminologyCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConditionDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationalMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalMedia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EducationTopics",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationTopics", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Medications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GenericName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BrandName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DosageForm = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Strength = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medications", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GivenName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FamilyName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true),
                    AccountId = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, collation: "Latin1_General_100_BIN2"),
                    AccountLinkHash = table.Column<string>(type: "varchar(64)", unicode: false, maxLength: 64, nullable: true, collation: "Latin1_General_100_BIN2"),
                    AccountLinkSubject = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true, collation: "Latin1_General_100_BIN2"),
                    AccountLinkExpiresAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.CheckConstraint("CK_Patients_AccountInvitation", "([AccountLinkHash] IS NULL AND [AccountLinkSubject] IS NULL AND [AccountLinkExpiresAt] IS NULL) OR ([AccountLinkHash] IS NOT NULL AND [AccountLinkSubject] IS NOT NULL AND [AccountLinkExpiresAt] IS NOT NULL AND [AccountId] IS NULL)");
                });

            migrationBuilder.CreateTable(
                name: "ProcedureDefinitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    TerminologySystem = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TerminologyCode = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProcedureDefinitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    ClinicianId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    ScheduledStartsAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ScheduledEndsAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CancellationReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.Id);
                    table.CheckConstraint("CK_Appointments_Time", "[ScheduledEndsAt] > [ScheduledStartsAt]");
                    table.ForeignKey(
                        name: "FK_Appointments_Clinicians_ClinicianId",
                        column: x => x.ClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecords",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    RecordNumber = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OpenedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    ClosedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecords", x => x.Id);
                    table.CheckConstraint("CK_MedicalRecords_Dates", "[ClosedAt] IS NULL OR [ClosedAt] >= [OpenedAt]");
                    table.ForeignKey(
                        name: "FK_MedicalRecords_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "CareEncounters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: true),
                    ClinicianId = table.Column<int>(type: "int", nullable: false),
                    Mode = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    EndedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareEncounters", x => x.Id);
                    table.UniqueConstraint("AK_CareEncounters_MedicalRecordId_Id", x => new { x.MedicalRecordId, x.Id });
                    table.CheckConstraint("CK_CareEncounters_Time", "[EndedAt] IS NULL OR [EndedAt] >= [StartedAt]");
                    table.ForeignKey(
                        name: "FK_CareEncounters_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CareEncounters_Clinicians_ClinicianId",
                        column: x => x.ClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CareEncounters_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "MedicalRecordAccessEvents",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    ActorAccountId = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Action = table.Column<int>(type: "int", nullable: false),
                    OccurredAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    AccessGranted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalRecordAccessEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalRecordAccessEvents_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PatientAllergies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    RecordedByClinicianId = table.Column<int>(type: "int", nullable: false),
                    MedicationId = table.Column<int>(type: "int", nullable: true),
                    SubstanceName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    ReactionDescription = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Verification = table.Column<int>(type: "int", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientAllergies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientAllergies_Clinicians_RecordedByClinicianId",
                        column: x => x.RecordedByClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientAllergies_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientAllergies_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClinicalNotes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CareEncounterId = table.Column<int>(type: "int", nullable: false),
                    AuthorClinicianId = table.Column<int>(type: "int", nullable: false),
                    AmendsNoteId = table.Column<int>(type: "int", nullable: true),
                    ChiefComplaint = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    History = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Examination = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Assessment = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Plan = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalNotes", x => x.Id);
                    table.UniqueConstraint("AK_ClinicalNotes_CareEncounterId_Id", x => new { x.CareEncounterId, x.Id });
                    table.ForeignKey(
                        name: "FK_ClinicalNotes_CareEncounters_CareEncounterId",
                        column: x => x.CareEncounterId,
                        principalTable: "CareEncounters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalNotes_ClinicalNotes_CareEncounterId_AmendsNoteId",
                        columns: x => new { x.CareEncounterId, x.AmendsNoteId },
                        principalTable: "ClinicalNotes",
                        principalColumns: new[] { "CareEncounterId", "Id" });
                    table.ForeignKey(
                        name: "FK_ClinicalNotes_Clinicians_AuthorClinicianId",
                        column: x => x.AuthorClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PatientConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    CareEncounterId = table.Column<int>(type: "int", nullable: true),
                    ConditionDefinitionId = table.Column<int>(type: "int", nullable: true),
                    RecordedByClinicianId = table.Column<int>(type: "int", nullable: false),
                    ClinicalName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OnsetOn = table.Column<DateOnly>(type: "date", nullable: true),
                    ResolvedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientConditions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PatientConditions_CareEncounters_MedicalRecordId_CareEncounterId",
                        columns: x => new { x.MedicalRecordId, x.CareEncounterId },
                        principalTable: "CareEncounters",
                        principalColumns: new[] { "MedicalRecordId", "Id" });
                    table.ForeignKey(
                        name: "FK_PatientConditions_Clinicians_RecordedByClinicianId",
                        column: x => x.RecordedByClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientConditions_ConditionDefinitions_ConditionDefinitionId",
                        column: x => x.ConditionDefinitionId,
                        principalTable: "ConditionDefinitions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientConditions_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CareEncounterId = table.Column<int>(type: "int", nullable: false),
                    PrescriberClinicianId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    IssuedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CancelledAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    CancellationReason = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    SharedWithPatientAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.Id);
                    table.CheckConstraint("CK_Prescriptions_Shared", "[SharedWithPatientAt] IS NULL OR ([Status] = 2 AND [IssuedAt] IS NOT NULL AND [CancelledAt] IS NULL AND [SharedWithPatientAt] >= [IssuedAt])");
                    table.ForeignKey(
                        name: "FK_Prescriptions_CareEncounters_CareEncounterId",
                        column: x => x.CareEncounterId,
                        principalTable: "CareEncounters",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Prescriptions_Clinicians_PrescriberClinicianId",
                        column: x => x.PrescriberClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SurgicalCases",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    CareEncounterId = table.Column<int>(type: "int", nullable: true),
                    ProcedureDefinitionId = table.Column<int>(type: "int", nullable: false),
                    SurgeonId = table.Column<int>(type: "int", nullable: false),
                    ScheduledAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PerformedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    OperativeReport = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacilityName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SurgicalCases", x => x.Id);
                    table.UniqueConstraint("AK_SurgicalCases_MedicalRecordId_Id", x => new { x.MedicalRecordId, x.Id });
                    table.ForeignKey(
                        name: "FK_SurgicalCases_CareEncounters_MedicalRecordId_CareEncounterId",
                        columns: x => new { x.MedicalRecordId, x.CareEncounterId },
                        principalTable: "CareEncounters",
                        principalColumns: new[] { "MedicalRecordId", "Id" });
                    table.ForeignKey(
                        name: "FK_SurgicalCases_Clinicians_SurgeonId",
                        column: x => x.SurgeonId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurgicalCases_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_SurgicalCases_ProcedureDefinitions_ProcedureDefinitionId",
                        column: x => x.ProcedureDefinitionId,
                        principalTable: "ProcedureDefinitions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrescriptionId = table.Column<int>(type: "int", nullable: false),
                    MedicationId = table.Column<int>(type: "int", nullable: false),
                    MedicationDisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    StrengthAtIssue = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DoseAmount = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: true),
                    DoseUnit = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    AdministrationRoute = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Frequency = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    StartsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    EndsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    Directions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionItems", x => x.Id);
                    table.CheckConstraint("CK_PrescriptionItems_Dates", "[EndsOn] IS NULL OR [StartsOn] IS NULL OR [EndsOn] >= [StartsOn]");
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PrescriptionItems_Prescriptions_PrescriptionId",
                        column: x => x.PrescriptionId,
                        principalTable: "Prescriptions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ClinicalAttachments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    CareEncounterId = table.Column<int>(type: "int", nullable: true),
                    SurgicalCaseId = table.Column<int>(type: "int", nullable: true),
                    PatientCareInstructionId = table.Column<int>(type: "int", nullable: true),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    StorageKey = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    SizeInBytes = table.Column<long>(type: "bigint", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClinicalAttachments", x => x.Id);
                    table.UniqueConstraint("AK_ClinicalAttachments_MedicalRecordId_Id", x => new { x.MedicalRecordId, x.Id });
                    table.CheckConstraint("CK_ClinicalAttachments_InstructionCase", "[PatientCareInstructionId] IS NULL OR [SurgicalCaseId] IS NOT NULL");
                    table.ForeignKey(
                        name: "FK_ClinicalAttachments_CareEncounters_MedicalRecordId_CareEncounterId",
                        columns: x => new { x.MedicalRecordId, x.CareEncounterId },
                        principalTable: "CareEncounters",
                        principalColumns: new[] { "MedicalRecordId", "Id" });
                    table.ForeignKey(
                        name: "FK_ClinicalAttachments_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ClinicalAttachments_SurgicalCases_MedicalRecordId_SurgicalCaseId",
                        columns: x => new { x.MedicalRecordId, x.SurgicalCaseId },
                        principalTable: "SurgicalCases",
                        principalColumns: new[] { "MedicalRecordId", "Id" });
                });

            migrationBuilder.CreateTable(
                name: "PatientConsents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MedicalRecordId = table.Column<int>(type: "int", nullable: false),
                    Purpose = table.Column<int>(type: "int", nullable: false),
                    ClinicalAttachmentId = table.Column<int>(type: "int", nullable: true),
                    ConsentTextVersion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GrantedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientConsents", x => x.Id);
                    table.CheckConstraint("CK_PatientConsents_Dates", "[RevokedAt] IS NULL OR [RevokedAt] >= [GrantedAt]");
                    table.ForeignKey(
                        name: "FK_PatientConsents_ClinicalAttachments_MedicalRecordId_ClinicalAttachmentId",
                        columns: x => new { x.MedicalRecordId, x.ClinicalAttachmentId },
                        principalTable: "ClinicalAttachments",
                        principalColumns: new[] { "MedicalRecordId", "Id" });
                    table.ForeignKey(
                        name: "FK_PatientConsents_MedicalRecords_MedicalRecordId",
                        column: x => x.MedicalRecordId,
                        principalTable: "MedicalRecords",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EducationalArticleRevisions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleId = table.Column<int>(type: "int", nullable: false),
                    VersionNumber = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    ReviewStatus = table.Column<int>(type: "int", nullable: false),
                    ReviewedByClinicianId = table.Column<int>(type: "int", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    PublishedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    NextReviewDueAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    ReviewComment = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalArticleRevisions", x => x.Id);
                    table.UniqueConstraint("AK_EducationalArticleRevisions_ArticleId_Id", x => new { x.ArticleId, x.Id });
                    table.CheckConstraint("CK_EducationalArticleRevisions_Version", "[VersionNumber] > 0");
                    table.ForeignKey(
                        name: "FK_EducationalArticleRevisions_Clinicians_ReviewedByClinicianId",
                        column: x => x.ReviewedByClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EducationalArticles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    TopicId = table.Column<int>(type: "int", nullable: false),
                    Slug = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    LanguageCode = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    Kind = table.Column<int>(type: "int", nullable: false),
                    ConditionDefinitionId = table.Column<int>(type: "int", nullable: true),
                    ProcedureDefinitionId = table.Column<int>(type: "int", nullable: true),
                    MedicationId = table.Column<int>(type: "int", nullable: true),
                    PublishedRevisionId = table.Column<int>(type: "int", nullable: true),
                    ArchivedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalArticles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationalArticles_ConditionDefinitions_ConditionDefinitionId",
                        column: x => x.ConditionDefinitionId,
                        principalTable: "ConditionDefinitions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EducationalArticles_EducationTopics_TopicId",
                        column: x => x.TopicId,
                        principalTable: "EducationTopics",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EducationalArticles_EducationalArticleRevisions_Id_PublishedRevisionId",
                        columns: x => new { x.Id, x.PublishedRevisionId },
                        principalTable: "EducationalArticleRevisions",
                        principalColumns: new[] { "ArticleId", "Id" });
                    table.ForeignKey(
                        name: "FK_EducationalArticles_Medications_MedicationId",
                        column: x => x.MedicationId,
                        principalTable: "Medications",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EducationalArticles_ProcedureDefinitions_ProcedureDefinitionId",
                        column: x => x.ProcedureDefinitionId,
                        principalTable: "ProcedureDefinitions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EducationalContentBlocks",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleRevisionId = table.Column<int>(type: "int", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    Heading = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Text = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalMediaId = table.Column<int>(type: "int", nullable: true),
                    Caption = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    AltText = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VideoTranscript = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalContentBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationalContentBlocks_EducationalArticleRevisions_ArticleRevisionId",
                        column: x => x.ArticleRevisionId,
                        principalTable: "EducationalArticleRevisions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EducationalContentBlocks_EducationalMedia_EducationalMediaId",
                        column: x => x.EducationalMediaId,
                        principalTable: "EducationalMedia",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EducationalSources",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleRevisionId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Publisher = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Url = table.Column<string>(type: "nvarchar(2048)", maxLength: 2048, nullable: true),
                    PublishedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    AccessedOn = table.Column<DateOnly>(type: "date", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EducationalSources", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EducationalSources_EducationalArticleRevisions_ArticleRevisionId",
                        column: x => x.ArticleRevisionId,
                        principalTable: "EducationalArticleRevisions",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PatientCareInstructions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SurgicalCaseId = table.Column<int>(type: "int", nullable: false),
                    AuthorClinicianId = table.Column<int>(type: "int", nullable: false),
                    SourceEducationalRevisionId = table.Column<int>(type: "int", nullable: true),
                    Stage = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Instructions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IssuedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    AcknowledgedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    WithdrawnAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    SharedWithPatientAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    IsDelete = table.Column<bool>(type: "bit", nullable: false),
                    Created = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LastModifiedBy = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PatientCareInstructions", x => x.Id);
                    table.UniqueConstraint("AK_PatientCareInstructions_SurgicalCaseId_Id", x => new { x.SurgicalCaseId, x.Id });
                    table.CheckConstraint("CK_PatientCareInstructions_Shared", "[SharedWithPatientAt] IS NULL OR ([IssuedAt] IS NOT NULL AND [WithdrawnAt] IS NULL AND [SharedWithPatientAt] >= [IssuedAt])");
                    table.ForeignKey(
                        name: "FK_PatientCareInstructions_Clinicians_AuthorClinicianId",
                        column: x => x.AuthorClinicianId,
                        principalTable: "Clinicians",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientCareInstructions_EducationalArticleRevisions_SourceEducationalRevisionId",
                        column: x => x.SourceEducationalRevisionId,
                        principalTable: "EducationalArticleRevisions",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PatientCareInstructions_SurgicalCases_SurgicalCaseId",
                        column: x => x.SurgicalCaseId,
                        principalTable: "SurgicalCases",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_ClinicianId_ScheduledStartsAt_ScheduledEndsAt",
                table: "Appointments",
                columns: new[] { "ClinicianId", "ScheduledStartsAt", "ScheduledEndsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId_ScheduledStartsAt_Id",
                table: "Appointments",
                columns: new[] { "PatientId", "ScheduledStartsAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_CareEncounters_AppointmentId",
                table: "CareEncounters",
                column: "AppointmentId",
                unique: true,
                filter: "[AppointmentId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CareEncounters_ClinicianId",
                table: "CareEncounters",
                column: "ClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalAttachments_MedicalRecordId_CareEncounterId",
                table: "ClinicalAttachments",
                columns: new[] { "MedicalRecordId", "CareEncounterId" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalAttachments_MedicalRecordId_SurgicalCaseId",
                table: "ClinicalAttachments",
                columns: new[] { "MedicalRecordId", "SurgicalCaseId" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalAttachments_SurgicalCaseId_PatientCareInstructionId",
                table: "ClinicalAttachments",
                columns: new[] { "SurgicalCaseId", "PatientCareInstructionId" });

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalNotes_AuthorClinicianId",
                table: "ClinicalNotes",
                column: "AuthorClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_ClinicalNotes_CareEncounterId_AmendsNoteId",
                table: "ClinicalNotes",
                columns: new[] { "CareEncounterId", "AmendsNoteId" });

            migrationBuilder.CreateIndex(
                name: "IX_Clinicians_AccountId",
                table: "Clinicians",
                column: "AccountId",
                unique: true,
                filter: "[AccountId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticleRevisions_ArticleId_VersionNumber",
                table: "EducationalArticleRevisions",
                columns: new[] { "ArticleId", "VersionNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticleRevisions_ReviewedByClinicianId",
                table: "EducationalArticleRevisions",
                column: "ReviewedByClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_ConditionDefinitionId",
                table: "EducationalArticles",
                column: "ConditionDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_Id_PublishedRevisionId",
                table: "EducationalArticles",
                columns: new[] { "Id", "PublishedRevisionId" });

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_LanguageCode_Slug",
                table: "EducationalArticles",
                columns: new[] { "LanguageCode", "Slug" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_MedicationId",
                table: "EducationalArticles",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_ProcedureDefinitionId",
                table: "EducationalArticles",
                column: "ProcedureDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalArticles_TopicId",
                table: "EducationalArticles",
                column: "TopicId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalContentBlocks_ArticleRevisionId_DisplayOrder",
                table: "EducationalContentBlocks",
                columns: new[] { "ArticleRevisionId", "DisplayOrder" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EducationalContentBlocks_EducationalMediaId",
                table: "EducationalContentBlocks",
                column: "EducationalMediaId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationalSources_ArticleRevisionId",
                table: "EducationalSources",
                column: "ArticleRevisionId");

            migrationBuilder.CreateIndex(
                name: "IX_EducationTopics_Slug",
                table: "EducationTopics",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecordAccessEvents_MedicalRecordId_OccurredAt_Id",
                table: "MedicalRecordAccessEvents",
                columns: new[] { "MedicalRecordId", "OccurredAt", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_PatientId",
                table: "MedicalRecords",
                column: "PatientId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MedicalRecords_RecordNumber",
                table: "MedicalRecords",
                column: "RecordNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergies_MedicalRecordId",
                table: "PatientAllergies",
                column: "MedicalRecordId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergies_MedicationId",
                table: "PatientAllergies",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientAllergies_RecordedByClinicianId",
                table: "PatientAllergies",
                column: "RecordedByClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCareInstructions_AuthorClinicianId",
                table: "PatientCareInstructions",
                column: "AuthorClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientCareInstructions_SourceEducationalRevisionId",
                table: "PatientCareInstructions",
                column: "SourceEducationalRevisionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConditions_ConditionDefinitionId",
                table: "PatientConditions",
                column: "ConditionDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConditions_MedicalRecordId_CareEncounterId",
                table: "PatientConditions",
                columns: new[] { "MedicalRecordId", "CareEncounterId" });

            migrationBuilder.CreateIndex(
                name: "IX_PatientConditions_RecordedByClinicianId",
                table: "PatientConditions",
                column: "RecordedByClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_PatientConsents_MedicalRecordId_ClinicalAttachmentId",
                table: "PatientConsents",
                columns: new[] { "MedicalRecordId", "ClinicalAttachmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_AccountId",
                table: "Patients",
                column: "AccountId",
                unique: true,
                filter: "[AccountId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_AccountLinkHash",
                table: "Patients",
                column: "AccountLinkHash",
                unique: true,
                filter: "[AccountLinkHash] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_MedicationId",
                table: "PrescriptionItems",
                column: "MedicationId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionItems_PrescriptionId",
                table: "PrescriptionItems",
                column: "PrescriptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_CareEncounterId",
                table: "Prescriptions",
                column: "CareEncounterId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PrescriberClinicianId",
                table: "Prescriptions",
                column: "PrescriberClinicianId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalCases_MedicalRecordId_CareEncounterId",
                table: "SurgicalCases",
                columns: new[] { "MedicalRecordId", "CareEncounterId" });

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalCases_ProcedureDefinitionId",
                table: "SurgicalCases",
                column: "ProcedureDefinitionId");

            migrationBuilder.CreateIndex(
                name: "IX_SurgicalCases_SurgeonId",
                table: "SurgicalCases",
                column: "SurgeonId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClinicalAttachments_PatientCareInstructions_SurgicalCaseId_PatientCareInstructionId",
                table: "ClinicalAttachments",
                columns: new[] { "SurgicalCaseId", "PatientCareInstructionId" },
                principalTable: "PatientCareInstructions",
                principalColumns: new[] { "SurgicalCaseId", "Id" });

            migrationBuilder.AddForeignKey(
                name: "FK_EducationalArticleRevisions_EducationalArticles_ArticleId",
                table: "EducationalArticleRevisions",
                column: "ArticleId",
                principalTable: "EducationalArticles",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EducationalArticleRevisions_Clinicians_ReviewedByClinicianId",
                table: "EducationalArticleRevisions");

            migrationBuilder.DropForeignKey(
                name: "FK_EducationalArticleRevisions_EducationalArticles_ArticleId",
                table: "EducationalArticleRevisions");

            migrationBuilder.DropTable(
                name: "ClinicalNotes");

            migrationBuilder.DropTable(
                name: "EducationalContentBlocks");

            migrationBuilder.DropTable(
                name: "EducationalSources");

            migrationBuilder.DropTable(
                name: "MedicalRecordAccessEvents");

            migrationBuilder.DropTable(
                name: "PatientAllergies");

            migrationBuilder.DropTable(
                name: "PatientConditions");

            migrationBuilder.DropTable(
                name: "PatientConsents");

            migrationBuilder.DropTable(
                name: "PrescriptionItems");

            migrationBuilder.DropTable(
                name: "EducationalMedia");

            migrationBuilder.DropTable(
                name: "ClinicalAttachments");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "PatientCareInstructions");

            migrationBuilder.DropTable(
                name: "SurgicalCases");

            migrationBuilder.DropTable(
                name: "CareEncounters");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "MedicalRecords");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Clinicians");

            migrationBuilder.DropTable(
                name: "EducationalArticles");

            migrationBuilder.DropTable(
                name: "ConditionDefinitions");

            migrationBuilder.DropTable(
                name: "EducationTopics");

            migrationBuilder.DropTable(
                name: "EducationalArticleRevisions");

            migrationBuilder.DropTable(
                name: "Medications");

            migrationBuilder.DropTable(
                name: "ProcedureDefinitions");
        }
    }
}
