-- Run through Seed-ClinicDemo.ps1. Both @ExpectedDatabase and @DemoLogin are SqlCommand parameters.
SET NOCOUNT ON;
SET XACT_ABORT ON;
IF @ExpectedDatabase IS NULL OR DB_ID() <= 4
    OR DB_NAME() COLLATE Latin1_General_100_BIN2 <> @ExpectedDatabase COLLATE Latin1_General_100_BIN2
    THROW 51000, 'Refusing to seed: wrong database or system database.', 1;
IF @DemoLogin IS NOT NULL AND DB_NAME() COLLATE Latin1_General_100_BIN2 <> N'ClinicDemo'
    THROW 51008, 'Account linking is only available on ClinicDemo.', 1;
IF OBJECT_ID(N'dbo.__EFMigrationsHistory', N'U') IS NULL
    THROW 51001, 'Apply the backend EF migrations to the selected test database first.', 1;
IF (SELECT COUNT(*) FROM dbo.__EFMigrationsHistory WHERE MigrationId IN
    (N'20261130193857_AddClinicalDomain', N'20261130211950_AddClinicIdentity')) <> 2
    THROW 51001, 'The selected test database is missing required backend migrations.', 1;

DECLARE @created datetime2(7) = SYSUTCDATETIME();
DECLARE @now datetimeoffset(7) = TODATETIMEOFFSET(@created, '+00:00');
DECLARE @past datetimeoffset(7) = DATEADD(day, -7, @now);
DECLARE @future datetimeoffset(7) = DATEADD(day, 2, @now);
DECLARE @added bit = 0, @linked bit = 0;
DECLARE @patient int, @record int, @lockResult int;
BEGIN TRY
    BEGIN TRANSACTION;
    EXEC @lockResult = sys.sp_getapplock @Resource = N'ClinicDemo-seed-v1', @LockMode = 'Exclusive',
        @LockOwner = 'Transaction', @LockTimeout = 10000;
    IF @lockResult < 0 THROW 51002, 'Another seed is running. Try again in a moment.', 1;

    SELECT @record = Id, @patient = PatientId FROM dbo.MedicalRecords WHERE RecordNumber = N'CLINIC-DEMO-SEED-V1-001';
    IF @record IS NULL
    BEGIN
        IF EXISTS (SELECT 1 FROM dbo.MedicalRecords WHERE RecordNumber = N'CLINIC-DEMO-SEED-V1-002')
            OR EXISTS (SELECT 1 FROM dbo.EducationTopics WHERE Slug IN (N'demo-clinic-visit', N'demo-clinic-followup'))
            OR EXISTS (SELECT 1 FROM dbo.EducationalArticles WHERE LanguageCode = N'fa' AND Slug IN
                (N'demo-first-visit', N'demo-follow-up', N'demo-reading-portal'))
            THROW 51003, 'A demo key is already in use. Seed cancelled; no rows changed.', 1;

        DECLARE @clinician int, @secondPatient int, @appointment int, @encounter int;
        DECLARE @procedure int, @medication int, @condition int, @surgery int, @prescription int;
        DECLARE @visitTopic int, @followupTopic int, @brand int, @type int, @secondType int;

        INSERT dbo.Clinicians (DisplayName, Specialty, IsDelete, Created, CreatedBy)
            VALUES (N'دکتر نمونهٔ کلینیک', N'پزشک آزمایشی', 0, @created, 0);
        SET @clinician = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.Patients (GivenName, FamilyName, DateOfBirth, IsDelete, Created, CreatedBy)
            VALUES (N'آوا', N'بیمار نمونه', '19940422', 0, @created, 0);
        SET @patient = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.Patients (GivenName, FamilyName, DateOfBirth, IsDelete, Created, CreatedBy)
            VALUES (N'آرین', N'بیمار نمونه', '19891007', 0, @created, 0);
        SET @secondPatient = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.MedicalRecords (PatientId, RecordNumber, OpenedAt, IsDelete, Created, CreatedBy)
            VALUES (@patient, N'CLINIC-DEMO-SEED-V1-001', DATEADD(day, -10, @now), 0, @created, 0);
        SET @record = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.MedicalRecords (PatientId, RecordNumber, OpenedAt, IsDelete, Created, CreatedBy)
            VALUES (@secondPatient, N'CLINIC-DEMO-SEED-V1-002', DATEADD(day, -10, @now), 0, @created, 0);

        INSERT dbo.Appointments (PatientId, ClinicianId, Mode, ScheduledStartsAt, ScheduledEndsAt, Status, IsDelete, Created, CreatedBy)
            VALUES (@patient, @clinician, 1, @past, DATEADD(minute, 30, @past), 3, 0, @created, 0);
        SET @appointment = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.Appointments (PatientId, ClinicianId, Mode, ScheduledStartsAt, ScheduledEndsAt, Status, CancellationReason, IsDelete, Created, CreatedBy)
            VALUES (@patient, @clinician, 2, @future, DATEADD(minute, 20, @future), 2, NULL, 0, @created, 0),
                   (@secondPatient, @clinician, 1, DATEADD(hour, 1, @future), DATEADD(minute, 90, @future), 1, NULL, 0, @created, 0),
                   (@secondPatient, @clinician, 1, DATEADD(day, -1, @now), DATEADD(minute, 30, DATEADD(day, -1, @now)), 4, N'لغو آزمایشی', 0, @created, 0);
        INSERT dbo.CareEncounters (MedicalRecordId, AppointmentId, ClinicianId, Mode, StartedAt, EndedAt, Status, IsDelete, Created, CreatedBy)
            VALUES (@record, @appointment, @clinician, 1, @past, DATEADD(minute, 25, @past), 2, 0, @created, 0);
        SET @encounter = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.ClinicalNotes (CareEncounterId, AuthorClinicianId, ChiefComplaint, Assessment, SignedAt, IsDelete, Created, CreatedBy)
            VALUES (@encounter, @clinician, N'پیگیری آزمایشی', N'یادداشت ساختگی برای بررسی نرم‌افزار', DATEADD(minute, 25, @past), 0, @created, 0);
        INSERT dbo.ConditionDefinitions (Name, IsDelete, Created, CreatedBy)
            VALUES (N'وضعیت بالینی نمونه (ساختگی)', 0, @created, 0);
        SET @condition = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.PatientConditions (MedicalRecordId, CareEncounterId, ConditionDefinitionId, RecordedByClinicianId, ClinicalName, Status, IsDelete, Created, CreatedBy)
            VALUES (@record, @encounter, @condition, @clinician, N'وضعیت بالینی نمونه (ساختگی)', 1, 0, @created, 0);
        INSERT dbo.ProcedureDefinitions (Name, IsDelete, Created, CreatedBy)
            VALUES (N'عمل نمونه (ساختگی)', 0, @created, 0);
        SET @procedure = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.Medications (GenericName, DosageForm, IsDelete, Created, CreatedBy)
            VALUES (N'داروی خیالی دمو', N'فرم نمونه', 0, @created, 0);
        SET @medication = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.SurgicalCases (MedicalRecordId, CareEncounterId, ProcedureDefinitionId, SurgeonId, ScheduledAt, Status, FacilityName, IsDelete, Created, CreatedBy)
            VALUES (@record, @encounter, @procedure, @clinician, DATEADD(day, 12, @now), 1, N'مرکز آزمایشی', 0, @created, 0);
        SET @surgery = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.PatientCareInstructions (SurgicalCaseId, AuthorClinicianId, Stage, Title, Instructions, IssuedAt, SharedWithPatientAt, IsDelete, Created, CreatedBy)
            VALUES (@surgery, @clinician, 1, N'راهنمای نمونهٔ پیش از مراجعه', N'این متن صرفاً برای نمایش تب مراقبت است و دستور پزشکی نیست.', @past, @past, 0, @created, 0),
                   (@surgery, @clinician, 3, N'یادداشت اشتراک‌گذاری‌نشده', N'این مورد نباید در پنل بیمار نمایش داده شود.', @past, NULL, 0, @created, 0);
        INSERT dbo.Prescriptions (CareEncounterId, PrescriberClinicianId, Status, IssuedAt, SharedWithPatientAt, IsDelete, Created, CreatedBy)
            VALUES (@encounter, @clinician, 2, @past, @past, 0, @created, 0);
        SET @prescription = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.PrescriptionItems (PrescriptionId, MedicationId, MedicationDisplayName, Directions, IsDelete, Created, CreatedBy)
            VALUES (@prescription, @medication, N'داروی خیالی دمو', N'نمونهٔ نرم‌افزاری؛ برای مصرف نیست.', 0, @created, 0);
        INSERT dbo.Prescriptions (CareEncounterId, PrescriberClinicianId, Status, IsDelete, Created, CreatedBy)
            VALUES (@encounter, @clinician, 1, 0, @created, 0);

        INSERT dbo.EducationTopics (Title, Slug, Description, DisplayOrder, IsDelete, Created, CreatedBy)
            VALUES (N'آشنایی با مطب (دمو)', N'demo-clinic-visit', N'موضوع‌های آموزشی نمونه برای پیش‌نمایش.', 10, 0, @created, 0);
        SET @visitTopic = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.EducationTopics (Title, Slug, Description, DisplayOrder, IsDelete, Created, CreatedBy)
            VALUES (N'پیگیری و پنل بیمار (دمو)', N'demo-clinic-followup', N'آشنایی با بخش‌های پنل بیمار.', 20, 0, @created, 0);
        SET @followupTopic = CONVERT(int, SCOPE_IDENTITY());
        DECLARE @articles TABLE (Id int, Slug nvarchar(160));
        INSERT dbo.EducationalArticles (TopicId, Slug, LanguageCode, Kind, IsDelete, Created, CreatedBy)
            OUTPUT inserted.Id, inserted.Slug INTO @articles
            VALUES (@visitTopic, N'demo-first-visit', N'fa', 1, 0, @created, 0),
                   (@followupTopic, N'demo-follow-up', N'fa', 1, 0, @created, 0),
                   (@followupTopic, N'demo-reading-portal', N'fa', 1, 0, @created, 0);
        DECLARE @revisions TABLE (Id int, ArticleId int);
        INSERT dbo.EducationalArticleRevisions (ArticleId, VersionNumber, Title, Summary, ReviewStatus, ReviewedByClinicianId, ReviewedAt, PublishedAt, IsDelete, Created, CreatedBy)
            OUTPUT inserted.Id, inserted.ArticleId INTO @revisions
            SELECT Id, 1, CASE Slug WHEN N'demo-first-visit' THEN N'اولین مراجعه به مطب'
                                    WHEN N'demo-follow-up' THEN N'پیگیری نوبت از طریق پنل'
                                    ELSE N'آشنایی با تب‌های پنل بیمار' END,
                N'مطلب ساختگی برای پیش‌نمایش بخش آموزش؛ توصیهٔ درمانی نیست.', 3, @clinician, @past, @past, 0, @created, 0
            FROM @articles;
        INSERT dbo.EducationalContentBlocks (ArticleRevisionId, DisplayOrder, Heading, [Text], IsDelete, Created, CreatedBy)
            SELECT r.Id, b.DisplayOrder, b.Heading, b.Body, 0, @created, 0
            FROM @revisions r
            JOIN @articles a ON a.Id = r.ArticleId
            CROSS APPLY (VALUES
                (1, N'موضوع این مطلب', CASE a.Slug
                    WHEN N'demo-first-visit' THEN N'این صفحه نمونه‌ای از بخش آموزش عمومی مطب است.'
                    WHEN N'demo-follow-up' THEN N'در تب نوبت‌ها، تاریخ و وضعیت هر نوبت نمایش داده می‌شود.'
                    ELSE N'پنل نمونه سه تب دارد: نوبت‌ها، نسخه‌ها و دستورهای مراقبت.' END),
                (2, N'یادآوری', N'این مطلب فقط برای تست نمایش و صفحه‌بندی است.')
            ) b(DisplayOrder, Heading, Body);
        UPDATE a SET PublishedRevisionId = r.Id FROM dbo.EducationalArticles a JOIN @revisions r ON r.ArticleId = a.Id;

        INSERT dbo.ProductBrands (Title, Summary, Description, IsActive, IsDelete, Created, CreatedBy)
            VALUES (N'برند نمونهٔ کلینیک', N'برند آزمایشی', N'فقط برای نمایش کاتالوگ', 1, 0, @created, 0);
        SET @brand = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.ProductTypes (Title, Summary, Description, IsActive, IsDelete, Created, CreatedBy)
            VALUES (N'لوازم مطب (دمو)', N'گروه نمونه', N'دستهٔ آزمایشی محصولات مطب', 1, 0, @created, 0);
        SET @type = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.ProductTypes (Title, Summary, Description, IsActive, IsDelete, Created, CreatedBy)
            VALUES (N'لوازم همراه (دمو)', N'گروه نمونه', N'دستهٔ آزمایشی محصولات همراه', 1, 0, @created, 0);
        SET @secondType = CONVERT(int, SCOPE_IDENTITY());
        INSERT dbo.Products (Title, Summary, Description, PictureUrl, Price, ProductBrandId, ProductTypeId, IsActive, IsDelete, Created, CreatedBy)
            SELECT p.Title, N'محصول نمایشی', N'نام، تصویر و قیمت صرفاً برای تست رابط کاربری‌اند.', N'image.jpeg', p.Price,
                   @brand, p.TypeId, 1, 0, @created, 0
            FROM (VALUES (N'جعبهٔ لوازم مطب (دمو)', 185000, @type), (N'پایهٔ رومیزی (دمو)', 240000, @type),
                         (N'کیف همراه (دمو)', 320000, @secondType), (N'محفظهٔ نگهداری (دمو)', 95000, @secondType)
            ) p(Title, Price, TypeId);
        SET @added = 1;
    END;

    -- Explicit demo-only link to the already-existing account. Never change users, passwords or roles.
    IF @DemoLogin IS NOT NULL
    BEGIN
        DECLARE @account nvarchar(256), @currentAccount nvarchar(256), @pending varchar(64);
        SELECT @account = Id FROM dbo.AspNetUsers WHERE NormalizedUserName = @DemoLogin;
        IF @account IS NULL THROW 51004, 'That login does not exist in ClinicDemo. No rows changed.', 1;
        SELECT @currentAccount = AccountId, @pending = AccountLinkHash FROM dbo.Patients WITH (UPDLOCK, HOLDLOCK)
            WHERE Id = @patient AND IsDelete = 0 AND GivenName = N'آوا' AND FamilyName = N'بیمار نمونه';
        IF @@ROWCOUNT <> 1 OR @pending IS NOT NULL OR EXISTS
            (SELECT 1 FROM dbo.MedicalRecords WHERE Id = @record AND IsDelete = 1)
            THROW 51005, 'The sample patient is unavailable or has a pending invitation.', 1;
        IF @currentAccount IS NOT NULL AND @currentAccount COLLATE Latin1_General_100_BIN2 <> @account COLLATE Latin1_General_100_BIN2
            THROW 51006, 'The sample patient is already linked to another account.', 1;
        IF EXISTS (SELECT 1 FROM dbo.Patients WITH (UPDLOCK, HOLDLOCK) WHERE AccountId = @account AND Id <> @patient)
            THROW 51007, 'That account is already linked to another patient.', 1;
        IF @currentAccount IS NULL
        BEGIN
            UPDATE dbo.Patients SET AccountId = @account, LastModified = @created, LastModifiedBy = 0 WHERE Id = @patient;
            INSERT dbo.MedicalRecordAccessEvents (MedicalRecordId, ActorAccountId, [Action], OccurredAt, AccessGranted)
                VALUES (@record, N'clinic-demo-seeder', 6, @now, 1);
            SET @linked = 1;
        END;
    END;
    COMMIT TRANSACTION;
    SELECT @added AS DataInserted, @linked AS PatientLinkedNow, @patient AS SamplePatientId;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
