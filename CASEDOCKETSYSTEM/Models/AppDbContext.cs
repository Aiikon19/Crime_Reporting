using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data.Entity;

namespace ComplaintSystem.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() : base("DefaultConnection")
        {
            Database.SetInitializer<AppDbContext>(null); // Disable migrations
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<CaseFile> CaseFiles { get; set; }
        public DbSet<Docket> Dockets { get; set; }
        public DbSet<EvidenceRecord> EvidenceRecords { get; set; }
        public DbSet<InvestigationEntry> InvestigationEntries { get; set; }
        public DbSet<Accused> Accused { get; set; }
        public DbSet<Witness> Witnesses { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Map entities to their respective tables
            modelBuilder.Entity<Accused>().ToTable("Accused");
            modelBuilder.Entity<Docket>().ToTable("Dockets");
            modelBuilder.Entity<InvestigationEntry>().ToTable("InvestigationEntries");
            modelBuilder.Entity<EvidenceRecord>().ToTable("EvidenceRecords");
            modelBuilder.Entity<CaseFile>().ToTable("CaseFiles");
            modelBuilder.Entity<Complaint>().ToTable("Complaints");
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Witness>().ToTable("Witnesses");

            base.OnModelCreating(modelBuilder);
        }
    }

    public enum ComplaintStatus
    {
        Submitted,
        InProgress,
        CaseAllegable,
        CaseFileCreated,
        CaseDocket
    }

    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public string OfficerID { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string ResidentialAddress { get; set; }
        public string FirstNames { get; set; }
        public string Surname { get; set; }
        public string IDNumber { get; set; }
    }

    public class Complaint
    {
        public int Id { get; set; }
        public int ComplainantId { get; set; }
        public string CrimeType { get; set; }
        public string Description { get; set; }
        public string AccusedNumber { get; set; }
        public ComplaintStatus Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public virtual User Complainant { get; set; }
        public virtual ICollection<EvidenceRecord> EvidenceRecords { get; set; } // Explicit navigation property
    }

    public class CaseFile
    {
        public int Id { get; set; }
        public int ComplaintId { get; set; }
        public int ChargeOfficerId { get; set; }
        public string Details { get; set; }
        public string CrimeType { get; set; }
        public ComplaintStatus ComplaintStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string IncidentLocation { get; set; }
        public string Station { get; set; }
        public string AgenciesInvolved { get; set; }
        public string Obstacles { get; set; }
        public string PendingActions { get; set; }

        public virtual Complaint Complaint { get; set; }
        public virtual User ChargeOfficer { get; set; }
        public virtual ICollection<Docket> Dockets { get; set; }
        public virtual ICollection<Witness> Witnesses { get; set; }
        public bool DocketEligible { get; internal set; }
    }

    public class Witness
    {
        public int Id { get; set; }
        public int CaseFileId { get; set; }
        public string Name { get; set; }
        public string Statement { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual CaseFile CaseFile { get; set; }
    }

    public class EvidenceRecord
    {
        public int Id { get; set; }
        public int ComplaintId { get; set; }
        public int DocketId { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public DateTime UploadDate { get; set; }
        public virtual Complaint Complaint { get; set; }
    }

    // Models/Docket.cs
    public class Docket
    {
        public int Id { get; set; } // Primary key
        public int CaseFileId { get; set; }
        public string Details { get; set; } // Added to match database
        public DateTime? CreatedDate { get; set; } // Nullable to match database

        // Remove [Key] from ComplaintId as it's not the primary key
        public int ComplaintId { get; set; }

        // Deceased Particulars - Part A
        public string DeceasedSurname { get; set; }
        public string DeceasedChristianNames { get; set; }
        public string DeceasedTitle { get; set; }
        public string DeceasedIdentityNumber { get; set; }
        public DateTime? DeceasedDateOfBirth { get; set; }
        public string DeceasedAge { get; set; }
        public string DeceasedRace { get; set; }
        public string DeceasedGender { get; set; }

        // Deceased Address
        public string DeceasedBuilding { get; set; }
        public string DeceasedStreetName { get; set; }
        public string DeceasedStreetNo { get; set; }
        public string DeceasedSuburb { get; set; }
        public string DeceasedTown { get; set; }
        public DateTime? DeceasedDateOfDeath { get; set; }
        public string DeceasedPlaceOfDeath { get; set; }
        public string DeceasedMortuary { get; set; }
        public string DeceasedMortuaryRefNo { get; set; }

        // Investigation Diary
        public virtual ICollection<InvestigationEntry> InvestigationEntries { get; set; }

        // Accused Particulars
        public virtual ICollection<Accused> AccusedPersons { get; set; }

        // Exhibits
        public string SAPS13RefNo { get; set; }
        public string SAPS43RefNo { get; set; }
        public DateTime? ExhibitDateToCourt { get; set; }
        public string ExhibitRecord { get; set; }
        public string ExhibitList { get; set; }
        public string ExhibitItemsSent { get; set; }
        public string ExhibitDisposal { get; set; }

        public virtual CaseFile CaseFile { get; set; }


        public virtual Complaint Complaint { get; set; }


        public virtual ICollection<EvidenceRecord> EvidenceRecords { get; set; }

    }

    // Models/InvestigationEntry.cs
    public class InvestigationEntry
    {
        public int Id { get; set; }
        public int DocketId { get; set; }
        public DateTime EntryDateTime { get; set; }
        public string InvestigationDetails { get; set; }
        public string PlotIncidentNo { get; set; }

        public virtual Docket Docket { get; set; }
    }

    // Models/Accused.cs
    public class Accused
    {
        public int Id { get; set; }
        public int DocketId { get; set; }
        public int AccusedNumber { get; set; }

        public string ChristianNames { get; set; }
        public string IdentityNumber { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string Age { get; set; }
        public string Race { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }
        public string Occupation { get; set; }
        public string Education { get; set; }
        public string PlaceOfBirth { get; set; }
        public string Nationality { get; set; }
        public string Language { get; set; }
        public string ResidentialAddress { get; set; }
        public string BusinessAddress { get; set; }
        public string BusinessTelNo { get; set; }
        public DateTime? ArrestDateTime { get; set; }
        public string SAPS14No { get; set; }
        public DateTime? FPTaken { get; set; }
        public DateTime? FPDispatched { get; set; }
        public DateTime? SAPS69Received { get; set; }
        public string FPNo { get; set; }
        public string FPResult { get; set; }
        public DateTime? FPForwarded { get; set; }
        public string CGNo { get; set; }
        public string PGNo { get; set; }
        public string AVNo { get; set; }
        public string VPNo { get; set; }
        public string KRNo { get; set; }

        public virtual Docket Docket { get; set; }
    }
}