using Domain.Entities.ClinicalReference;
using Domain.Entities.Education;
using Domain.Entities.PatientCare;
using Domain.Entities.ProductEntities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) {}
        public DbSet<Product> Products => Set<Product>();
        public DbSet<ProductBrand> ProductBrands => Set<ProductBrand>();
        public DbSet<ProductType> ProductTypes => Set<ProductType>();

        public DbSet<ConditionDefinition> ConditionDefinitions => Set<ConditionDefinition>();
        public DbSet<ProcedureDefinition> ProcedureDefinitions => Set<ProcedureDefinition>();
        public DbSet<Medication> Medications => Set<Medication>();
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Clinician> Clinicians => Set<Clinician>();
        public DbSet<MedicalRecord> MedicalRecords => Set<MedicalRecord>();
        public DbSet<Appointment> Appointments => Set<Appointment>();
        public DbSet<CareEncounter> CareEncounters => Set<CareEncounter>();
        public DbSet<ClinicalNote> ClinicalNotes => Set<ClinicalNote>();
        public DbSet<PatientCondition> PatientConditions => Set<PatientCondition>();
        public DbSet<PatientAllergy> PatientAllergies => Set<PatientAllergy>();
        public DbSet<SurgicalCase> SurgicalCases => Set<SurgicalCase>();
        public DbSet<PatientCareInstruction> PatientCareInstructions => Set<PatientCareInstruction>();
        public DbSet<Prescription> Prescriptions => Set<Prescription>();
        public DbSet<PrescriptionItem> PrescriptionItems => Set<PrescriptionItem>();
        public DbSet<ClinicalAttachment> ClinicalAttachments => Set<ClinicalAttachment>();
        public DbSet<PatientConsent> PatientConsents => Set<PatientConsent>();
        public DbSet<MedicalRecordAccessEvent> MedicalRecordAccessEvents => Set<MedicalRecordAccessEvent>();
        public DbSet<EducationTopic> EducationTopics => Set<EducationTopic>();
        public DbSet<EducationalArticle> EducationalArticles => Set<EducationalArticle>();
        public DbSet<EducationalArticleRevision> EducationalArticleRevisions => Set<EducationalArticleRevision>();
        public DbSet<EducationalContentBlock> EducationalContentBlocks => Set<EducationalContentBlock>();
        public DbSet<EducationalMedia> EducationalMedia => Set<EducationalMedia>();
        public DbSet<EducationalSource> EducationalSources => Set<EducationalSource>();


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            modelBuilder.Entity<Product>().HasQueryFilter(x=>x.IsDelete == false);
            modelBuilder.Entity<ProductBrand>().HasQueryFilter(x => x.IsDelete == false);
            modelBuilder.Entity<ProductType>().HasQueryFilter(x => x.IsDelete == false);
        }
    }
}
