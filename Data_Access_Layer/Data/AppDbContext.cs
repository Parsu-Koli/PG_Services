using Microsoft.EntityFrameworkCore;
using Data_Access_Layer.Models;

namespace Data_Access_Layer.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        // User Management
        public DbSet<User> Users { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        // PG Structure
        public DbSet<Pg> Pgs { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Bed> Beds { get; set; }

        // Tenancy Management
        public DbSet<Tenancy> Tenancies { get; set; }
        public DbSet<TenantDocument> TenantDocuments { get; set; }

        // Billing & Payments
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }

        // Utilities
        public DbSet<MeterReading> MeterReadings { get; set; }
        public DbSet<ElectricityShare> ElectricityShares { get; set; }

        // Support & Maintenance
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintUpdate> ComplaintUpdates { get; set; }

        // PG Management
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<VacancyShare> VacancyShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===================== USER CONFIGURATION =====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.Phone).IsUnique().HasDatabaseName("IX_User_Phone_Unique");
                entity.HasIndex(e => e.Email).HasDatabaseName("IX_User_Email");

                entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.AvatarUrl).HasMaxLength(500);
                entity.Property(e => e.Language).HasMaxLength(10).HasDefaultValue("hi");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation properties
                entity.HasMany(e => e.Memberships)
                    .WithOne(m => m.User)
                    .HasForeignKey(m => m.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Tenancies)
                    .WithOne(t => t.Tenant)
                    .HasForeignKey(t => t.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MeterReadings)
                    .WithOne(m => m.RecordedByUser)
                    .HasForeignKey(m => m.RecordedBy)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.ComplaintsAssigned)
                    .WithOne(c => c.AssignedToUser)
                    .HasForeignKey(c => c.AssignedTo)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(e => e.ComplaintUpdates)
                    .WithOne(cu => cu.ByUser)
                    .HasForeignKey(cu => cu.ByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasMany(e => e.Notifications)
                    .WithOne(n => n.User)
                    .HasForeignKey(n => n.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== PG CONFIGURATION =====================
            modelBuilder.Entity<Pg>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.OwnerId).HasDatabaseName("IX_Pg_OwnerId");

                entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Address).HasMaxLength(500).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Pincode).HasMaxLength(10).IsRequired();
                entity.Property(e => e.OwnerId).IsRequired();
                entity.Property(e => e.RentDueDay).HasDefaultValue(1);
                entity.Property(e => e.ElectricityRatePerUnit).HasPrecision(10, 2);
                entity.Property(e => e.LateFeePerDay).HasPrecision(10, 2);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Foreign key to Owner
                entity.HasOne(e => e.Owner)
                    .WithMany()
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Navigation properties
                entity.HasMany(e => e.Rooms)
                    .WithOne(r => r.Pg)
                    .HasForeignKey(r => r.PgId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Beds)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Memberships)
                    .WithOne(m => m.Pg)
                    .HasForeignKey(m => m.PgId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Tenancies)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Documents)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Invoices)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Payments)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MeterReadings)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.ElectricityShares)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Complaints)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.ComplaintUpdates)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MenuItems)
                    .WithOne(mi => mi.Pg)
                    .HasForeignKey(mi => mi.PgId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Notifications)
                    .WithOne()
                    .HasForeignKey("PgId")
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.VacancyShares)
                    .WithOne(vs => vs.Pg)
                    .HasForeignKey(vs => vs.PgId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== MEMBERSHIP CONFIGURATION =====================
            modelBuilder.Entity<Membership>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.UserId, e.PgId }).IsUnique().HasDatabaseName("IX_Membership_UserId_PgId_Unique");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Membership_PgId");

                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(20);
                entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== ROOM CONFIGURATION =====================
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.PgId, e.RoomNo }).HasDatabaseName("IX_Room_PgId_RoomNo");

                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.RoomNo).IsRequired();
                entity.Property(e => e.Floor).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(20).IsRequired(); // AC / non-AC
                entity.Property(e => e.Capacity).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.Beds)
                    .WithOne(b => b.Room)
                    .HasForeignKey(b => b.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.MeterReadings)
                    .WithOne(m => m.Room)
                    .HasForeignKey(m => m.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== BED CONFIGURATION =====================
            modelBuilder.Entity<Bed>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.PgId, e.BedLabel }).HasDatabaseName("IX_Bed_PgId_BedLabel");
                entity.HasIndex(e => e.RoomId).HasDatabaseName("IX_Bed_RoomId");

                entity.Property(e => e.RoomId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.BedLabel).HasMaxLength(50).IsRequired();
                entity.Property(e => e.MonthlyRent).HasPrecision(12, 2).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("vacant");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.Tenancies)
                    .WithOne(t => t.Bed)
                    .HasForeignKey(t => t.BedId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ===================== TENANCY CONFIGURATION =====================
            modelBuilder.Entity<Tenancy>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.BedId, e.Status }).HasDatabaseName("IX_Tenancy_BedId_Status");
                entity.HasIndex(e => e.TenantId).HasDatabaseName("IX_Tenancy_TenantId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Tenancy_PgId");

                entity.Property(e => e.TenantId).IsRequired();
                entity.Property(e => e.BedId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Rent).HasPrecision(12, 2).IsRequired();
                entity.Property(e => e.DepositAmount).HasPrecision(12, 2).IsRequired();
                entity.Property(e => e.DepositStatus).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(e => e.MoveInDate).HasColumnType("datetime2").IsRequired();
                entity.Property(e => e.MoveOutDate).HasColumnType("datetime2");
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("active");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.Invoices)
                    .WithOne(i => i.Tenancy)
                    .HasForeignKey(i => i.TenancyId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Documents)
                    .WithOne(d => d.Tenancy)
                    .HasForeignKey(d => d.TenancyId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== TENANT DOCUMENT CONFIGURATION =====================
            modelBuilder.Entity<TenantDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TenancyId).HasDatabaseName("IX_TenantDocument_TenancyId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_TenantDocument_PgId");

                entity.Property(e => e.TenancyId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
                entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Verified).HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== INVOICE CONFIGURATION =====================
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.TenancyId, e.Period }).IsUnique().HasDatabaseName("IX_Invoice_TenancyId_Period_Unique");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Invoice_PgId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Invoice_Status");

                entity.Property(e => e.TenancyId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Period).HasMaxLength(7).IsRequired(); // YYYY-MM
                entity.Property(e => e.RentAmount).IsRequired();
                entity.Property(e => e.ElectricityAmount).HasDefaultValue(0L);
                entity.Property(e => e.Total).IsRequired();
                entity.Property(e => e.DueDate).HasColumnType("datetime2").IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.Payments)
                    .WithOne(p => p.Invoice)
                    .HasForeignKey(p => p.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== PAYMENT CONFIGURATION =====================
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.InvoiceId).HasDatabaseName("IX_Payment_InvoiceId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Payment_PgId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Payment_Status");

                entity.Property(e => e.InvoiceId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.Method).HasMaxLength(20).IsRequired();
                entity.Property(e => e.GatewayOrderId).HasMaxLength(100);
                entity.Property(e => e.GatewayPaymentId).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(e => e.PaidAt).HasColumnType("datetime2");
                entity.Property(e => e.ReceiptUrl).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== METER READING CONFIGURATION =====================
            modelBuilder.Entity<MeterReading>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.RoomId, e.Period }).IsUnique().HasDatabaseName("IX_MeterReading_RoomId_Period_Unique");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_MeterReading_PgId");

                entity.Property(e => e.RoomId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Period).HasMaxLength(7).IsRequired(); // YYYY-MM
                entity.Property(e => e.PreviousReading).IsRequired();
                entity.Property(e => e.CurrentReading).IsRequired();
                entity.Property(e => e.Units).IsRequired();
                entity.Property(e => e.Rate).HasPrecision(10, 2).IsRequired();
                entity.Property(e => e.TotalAmount).IsRequired();
                entity.Property(e => e.RecordedBy).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.ElectricityShares)
                    .WithOne(es => es.MeterReading)
                    .HasForeignKey(es => es.MeterReadingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== ELECTRICITY SHARE CONFIGURATION =====================
            modelBuilder.Entity<ElectricityShare>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.MeterReadingId, e.TenancyId }).IsUnique().HasDatabaseName("IX_ElectricityShare_MeterReadingId_TenancyId_Unique");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_ElectricityShare_PgId");

                entity.Property(e => e.MeterReadingId).IsRequired();
                entity.Property(e => e.TenancyId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== COMPLAINT CONFIGURATION =====================
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.TenancyId).HasDatabaseName("IX_Complaint_TenancyId");
                entity.HasIndex(e => e.RoomId).HasDatabaseName("IX_Complaint_RoomId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Complaint_PgId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Complaint_Status");

                entity.Property(e => e.TenancyId).IsRequired();
                entity.Property(e => e.RoomId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
                entity.Property(e => e.PhotoUrl).HasMaxLength(500);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("new");
                entity.Property(e => e.AssignedTo);
                entity.Property(e => e.ResolvedAt).HasColumnType("datetime2");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");

                // Navigation
                entity.HasMany(e => e.Updates)
                    .WithOne(cu => cu.Complaint)
                    .HasForeignKey(cu => cu.ComplaintId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ===================== COMPLAINT UPDATE CONFIGURATION =====================
            modelBuilder.Entity<ComplaintUpdate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.ComplaintId).HasDatabaseName("IX_ComplaintUpdate_ComplaintId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_ComplaintUpdate_PgId");

                entity.Property(e => e.ComplaintId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Note).HasMaxLength(1000).IsRequired();
                entity.Property(e => e.ByUserId).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== MENU ITEM CONFIGURATION =====================
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => new { e.PgId, e.DayOfWeek, e.Meal }).HasDatabaseName("IX_MenuItem_PgId_DayOfWeek_Meal");

                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.DayOfWeek).IsRequired(); // 0-6
                entity.Property(e => e.Meal).HasMaxLength(20).IsRequired();
                entity.Property(e => e.ItemsText).IsRequired();
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== NOTIFICATION CONFIGURATION =====================
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.UserId).HasDatabaseName("IX_Notification_UserId");
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_Notification_PgId");
                entity.HasIndex(e => e.Status).HasDatabaseName("IX_Notification_Status");

                entity.Property(e => e.UserId).IsRequired();
                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.Channel).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Payload).IsRequired();
                entity.Property(e => e.SentAt).HasColumnType("datetime2");
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending");
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });

            // ===================== VACANCY SHARE CONFIGURATION =====================
            modelBuilder.Entity<VacancyShare>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(e => e.PgId).HasDatabaseName("IX_VacancyShare_PgId");
                entity.HasIndex(e => e.PublicSlug).IsUnique().HasDatabaseName("IX_VacancyShare_PublicSlug_Unique");

                entity.Property(e => e.PgId).IsRequired();
                entity.Property(e => e.PublicSlug).HasMaxLength(255).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasColumnType("datetime2").ValueGeneratedOnAdd().HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasColumnType("datetime2").ValueGeneratedOnAddOrUpdate().HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}
