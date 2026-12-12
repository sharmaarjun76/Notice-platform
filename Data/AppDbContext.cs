using Microsoft.EntityFrameworkCore;
using NoticePlatform.Models;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;

namespace NoticePlatform.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles => Set<Role>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Notice> Notices => Set<Notice>();
    public DbSet<RiskReview> RiskReviews => Set<RiskReview>();
    public DbSet<ReviewNotice> ReviewNotices => Set<ReviewNotice>();
    public DbSet<ReviewShare> ReviewShares => Set<ReviewShare>();
    public DbSet<Comment> Comments => Set<Comment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Role>().HasKey(x => x.RoleId);
        b.Entity<User>().HasKey(x => x.UserId);
        b.Entity<Notice>().HasKey(x => x.NoticeId);
        b.Entity<RiskReview>().HasKey(x => x.ReviewId);
        b.Entity<ReviewNotice>().HasKey(x => new { x.ReviewId, x.NoticeId });
        b.Entity<Comment>().HasKey(x => x.CommentId);
        b.Entity<ReviewShare>().HasKey(x => x.ShareId);

        b.Entity<Comment>().HasOne(c => c.ReviewNotice).WithMany(r => r.Comments)
            .HasForeignKey(c => new { c.ReviewId, c.NoticeId });
        b.Entity<RiskReview>().HasOne(r => r.Creator).WithMany().HasForeignKey(r => r.CreatedBy);
        b.Entity<ReviewShare>().HasOne(s => s.Customer).WithMany().HasForeignKey(s => s.CustomerUserId);
        b.Entity<ReviewShare>().HasOne(s => s.RiskReview).WithMany(r => r.Shares).HasForeignKey(s => s.ReviewId);

        // Seed data
        b.Entity<Role>().HasData(
            new Role { RoleId = 1, RoleName = "Employee" },
            new Role { RoleId = 2, RoleName = "Customer" }
        );

        // Hash password function
        string Hash(string p) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(p)));

        // Seed test users
        b.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                FullName = "John Employee",
                Email = "john@company.com",
                PasswordHash = Hash("password123"),
                CompanyName = "ANDtr Corp",
                RoleId = 1,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1, 10, 0, 0)
            },
            new User
            {
                UserId = 2,
                FullName = "Jane Customer",
                Email = "jane@customer.com",
                PasswordHash = Hash("password123"),
                CompanyName = "ABC Medical",
                RoleId = 2,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1, 10, 0, 0)
            },
            new User
            {
                UserId = 3,
                FullName = "Sales Support",
                Email = "sales@acme.com",
                PasswordHash = Hash("password"),
                CompanyName = "ACME Inc",
                RoleId = 2,
                IsActive = true,
                CreatedDate = new DateTime(2025, 1, 1, 10, 0, 0)
            }
        );

        // Seed sample notices
        b.Entity<Notice>().HasData(
            new Notice
            {
                NoticeId = 1,
                ReferenceNumber = "FSN-001",
                Title = "Infusion Pump Battery Failure",
                DeviceName = "Infusion Pump X200",
                Manufacturer = "MedTech Solutions",
                NoticeType = "Safety Alert",
                RiskLevel = "High",
                Description = "Battery may fail unexpectedly during infusion causing treatment interruption.",
                ActionRequired = "Contact manufacturer for battery replacement kit",
                Country = "USA",
                DateIssued = new DateTime(2025, 3, 10),
                SourceUrl = "https://example.com/notice/001"
            },
            new Notice
            {
                NoticeId = 2,
                ReferenceNumber = "FSN-002",
                Title = "Pacemaker Software Update",
                DeviceName = "CardioPace 5",
                Manufacturer = "CardioDevices Inc",
                NoticeType = "Software Update",
                RiskLevel = "Medium",
                Description = "Software fault may cause incorrect pacing rate in certain conditions.",
                ActionRequired = "Schedule software update with authorized service center",
                Country = "USA",
                DateIssued = new DateTime(2025, 5, 2),
                SourceUrl = "https://example.com/notice/002"
            },
            new Notice
            {
                NoticeId = 3,
                ReferenceNumber = "FSN-003",
                Title = "Syringe Plunger Defect",
                DeviceName = "SafeSyringe 10ml",
                Manufacturer = "InjectionTech",
                NoticeType = "Product Recall",
                RiskLevel = "High",
                Description = "Plunger may detach during use causing uncontrolled injection.",
                ActionRequired = "Discontinue use immediately and return to supplier",
                Country = "EU",
                DateIssued = new DateTime(2025, 1, 20),
                SourceUrl = "https://example.com/notice/003"
            },
            new Notice
            {
                NoticeId = 4,
                ReferenceNumber = "FSN-004",
                Title = "Ventilator Alarm Malfunction",
                DeviceName = "BreathEasy V3",
                Manufacturer = "RespiCare",
                NoticeType = "Safety Alert",
                RiskLevel = "Critical",
                Description = "Alarm may not sound on low oxygen levels in rare cases.",
                ActionRequired = "Implement manual monitoring protocol and firmware update",
                Country = "USA",
                DateIssued = new DateTime(2025, 6, 15),
                SourceUrl = "https://example.com/notice/004"
            }
        );
    }
}