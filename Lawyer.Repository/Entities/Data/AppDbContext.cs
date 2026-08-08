using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Enums;

namespace Lawyer.Repository.Entities.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        
        public DbSet<User> Users { get; set; }
        public DbSet<RevokedToken> RevokedTokens { get; set; }
        public DbSet<LawyerInfo> LawyerInfos { get; set; }
        public DbSet<CaseInfo> CaseInfos { get; set; }
        public DbSet<CaseNote> CaseNotes { get; set; }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(u => u.Id);

                entity.Property(u => u.FullName)
                      .IsRequired()
                      .HasMaxLength(150);

                entity.Property(u => u.Phone)
                      .HasMaxLength(30);

                entity.Property(u => u.Address)
                      .HasMaxLength(50);

                entity.Property(u => u.City)
                      .HasMaxLength(100);

                entity.Property(u => u.ProfilePhoto)
                      .HasMaxLength(100);

                entity.Property(u => u.UserType)
                      .HasMaxLength(50);

                entity.Property(u => u.PasswordHash)
                      .IsRequired()
                      .HasMaxLength(256);

                entity.Property(u => u.IsActive)
                      .HasDefaultValue(true);

                entity.Property(u => u.CreatedBy)
                      .HasMaxLength(100);

                entity.Property(u => u.UpdatedBy)
                      .HasMaxLength(100);

                entity.Property(u => u.CreatedOn)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(u => u.Email)
                      .IsUnique()
                      .HasFilter("[Email] IS NOT NULL");
            });

            modelBuilder.Entity<LawyerInfo>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.Property(l => l.FirstName)
                      .HasMaxLength(100);

                entity.Property(l => l.LastName)
                      .HasMaxLength(100);

                entity.Property(l => l.Phone)
                      .HasMaxLength(30);

                entity.Property(l => l.Email)
                      .HasMaxLength(150);

                entity.Property(l => l.ProfilePhoto)
                      .HasMaxLength(200);

                entity.Property(l => l.Rating)
                      .HasColumnType("decimal(3,1)");

                entity.Property(l => l.Reviews);

                entity.Property(l => l.IsActive)
                      .HasDefaultValue(true);

                entity.Property(l => l.CreatedBy)
                      .HasMaxLength(100);

                entity.Property(l => l.UpdatedBy)
                      .HasMaxLength(100);

                entity.Property(l => l.CreatedOn)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(l => l.Email)
                      .HasFilter("[Email] IS NOT NULL");
            });

            modelBuilder.Entity<CaseInfo>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.CaseId)
                      .HasMaxLength(100);

                entity.Property(c => c.CaseType)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(c => c.SubmissionMethod)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(c => c.File_Location)
                      .HasMaxLength(500);

                entity.Property(c => c.File_Path)
                      .HasMaxLength(500);

                entity.Property(c => c.Appointment_Type)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(c => c.AppointmentDate)
                      .HasColumnType("datetime2");

                entity.Property(c => c.Status)
                      .HasConversion<string>()
                      .HasMaxLength(50);

                entity.Property(c => c.CaseNumber)
                      .HasMaxLength(100);

                entity.Property(c => c.Court)
                      .HasMaxLength(200);

                entity.Property(c => c.ScheduleStatus)
                      .HasMaxLength(100);

                entity.Property(c => c.Under_Section)
                      .HasMaxLength(200);

                entity.Property(c => c.Advocate)
                      .HasMaxLength(200);

                entity.Property(c => c.CreatedBy)
                      .HasMaxLength(100);

                entity.Property(c => c.UpdatedBy)
                      .HasMaxLength(100);

                entity.Property(c => c.CreatedOn)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<CaseNote>(entity =>
            {
                entity.HasKey(n => n.Id);

                entity.Property(n => n.CaseId)
                      .HasMaxLength(100);

                entity.Property(n => n.Notes)
                      .HasColumnType("nvarchar(max)");

                entity.Property(n => n.CreatedBy)
                      .HasMaxLength(100);

                entity.Property(n => n.UpdatedBy)
                      .HasMaxLength(100);

                entity.Property(n => n.CreatedOn)
                      .HasDefaultValueSql("GETUTCDATE()");
            });

            modelBuilder.Entity<RevokedToken>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Jti)
                      .IsRequired()
                      .HasMaxLength(100);
                entity.HasIndex(r => r.Jti).IsUnique();
                entity.Property(r => r.RevokedAt).IsRequired();
                entity.Property(r => r.ExpiresAt).IsRequired();
            });

        }
    }
}

