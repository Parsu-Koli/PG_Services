using Microsoft.EntityFrameworkCore;
using Data_Access_Layer.Models;

namespace Data_Access_Layer.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Pg> Pgs { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Tenancy> Tenancies { get; set; }
        public DbSet<TenantDocument> TenantDocuments { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<MeterReading> MeterReadings { get; set; }
        public DbSet<ElectricityShare> ElectricityShares { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<ComplaintUpdate> ComplaintUpdates { get; set; }
        public DbSet<VacancyShare> VacancyShares { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ==================== USER ====================
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Phone).HasMaxLength(20).IsRequired();
                entity.HasIndex(e => e.Phone).IsUnique();
                entity.Property(e => e.Email).HasMaxLength(255);
                entity.Property(e => e.AvatarUrl).HasMaxLength(500);
                entity.Property(e => e.Language).HasMaxLength(10).HasDefaultValue("hi").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
            });

            // ==================== PG ====================
            modelBuilder.Entity<Pg>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).HasMaxLength(255).IsRequired();
                entity.Property(e => e.Address).HasMaxLength(500).IsRequired();
                entity.Property(e => e.City).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Pincode).HasMaxLength(10).IsRequired();
                entity.Property(e => e.OwnerId).IsRequired();
                entity.Property(e => e.RentDueDay).HasDefaultValue(1);
                entity.Property(e => e.ElectricityRatePerUnit).HasPrecision(10, 2);
                entity.Property(e => e.LateFeePerDay).HasPrecision(10, 2);
                entity.Property(e => e.ContactPhone).HasMaxLength(20);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Pg -> User (Owner) - RESTRICT to prevent cascading issue with User references
                entity.HasOne(e => e.Owner)
                    .WithMany()
                    .HasForeignKey(e => e.OwnerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ==================== MEMBERSHIP ====================
            modelBuilder.Entity<Membership>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Role).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Membership -> User (CASCADE - natural ownership from User)
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Memberships)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Membership -> Pg (CASCADE - natural ownership from Pg)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Memberships)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== ROOM ====================
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.RoomNo).IsRequired();
                entity.Property(e => e.Floor).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Capacity).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Room -> Pg (CASCADE - natural ownership from Pg)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Rooms)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== BED ====================
            modelBuilder.Entity<Bed>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BedLabel).HasMaxLength(50).IsRequired();
                entity.Property(e => e.MonthlyRent).HasPrecision(12, 2);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("vacant").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Bed -> Room (CASCADE - natural ownership)
                entity.HasOne(e => e.Room)
                    .WithMany(r => r.Beds)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Bed -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Beds)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== TENANCY ====================
            modelBuilder.Entity<Tenancy>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Rent).HasPrecision(12, 2);
                entity.Property(e => e.DepositAmount).HasPrecision(12, 2);
                entity.Property(e => e.DepositStatus).HasMaxLength(20).HasDefaultValue("pending").IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("active").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Tenancy -> User (Tenant) (CASCADE - natural ownership from User)
                entity.HasOne(e => e.Tenant)
                    .WithMany(u => u.Tenancies)
                    .HasForeignKey(e => e.TenantId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Tenancy -> Bed (NO ACTION - prevent cascade through Bed->Room->Pg)
                entity.HasOne(e => e.Bed)
                    .WithMany(b => b.Tenancies)
                    .HasForeignKey(e => e.BedId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Tenancy -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Tenancies)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== TENANT DOCUMENT ====================
            modelBuilder.Entity<TenantDocument>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
                entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();
                entity.Property(e => e.Verified).HasDefaultValue(false);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // TenantDocument -> Tenancy (CASCADE - natural ownership)
                entity.HasOne(e => e.Tenancy)
                    .WithMany(t => t.Documents)
                    .HasForeignKey(e => e.TenancyId)
                    .OnDelete(DeleteBehavior.Cascade);

                // TenantDocument -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Documents)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== MENU ITEM ====================
            modelBuilder.Entity<MenuItem>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.DayOfWeek).IsRequired();
                entity.Property(e => e.Meal).HasMaxLength(20).IsRequired();
                entity.Property(e => e.ItemsText).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // MenuItem -> Pg (CASCADE - natural ownership)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.MenuItems)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // ==================== NOTIFICATION ====================
            modelBuilder.Entity<Notification>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Channel).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Type).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Payload).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Notification -> User (CASCADE - natural ownership from User)
                entity.HasOne(e => e.User)
                    .WithMany(u => u.Notifications)
                    .HasForeignKey(e => e.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Notification -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Notifications)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== METER READING ====================
            modelBuilder.Entity<MeterReading>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Period).HasMaxLength(7).IsRequired();
                entity.Property(e => e.PreviousReading).IsRequired();
                entity.Property(e => e.CurrentReading).IsRequired();
                entity.Property(e => e.Units).IsRequired();
                entity.Property(e => e.Rate).HasPrecision(10, 2);
                entity.Property(e => e.TotalAmount).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // MeterReading -> Room (CASCADE - natural ownership)
                entity.HasOne(e => e.Room)
                    .WithMany(r => r.MeterReadings)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                // MeterReading -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.MeterReadings)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);

                // MeterReading -> User (RecordedBy) (RESTRICT - audit reference, not an ownership relationship)
                entity.HasOne(e => e.RecordedByUser)
                    .WithMany(u => u.MeterReadings)
                    .HasForeignKey(e => e.RecordedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // ==================== ELECTRICITY SHARE ====================
            modelBuilder.Entity<ElectricityShare>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // ElectricityShare -> MeterReading (CASCADE - natural ownership)
                entity.HasOne(e => e.MeterReading)
                    .WithMany(m => m.ElectricityShares)
                    .HasForeignKey(e => e.MeterReadingId)
                    .OnDelete(DeleteBehavior.Cascade);

                // ElectricityShare -> Tenancy (NO ACTION - reference, not ownership)
                entity.HasOne(e => e.Tenancy)
                    .WithMany(t => t.ElectricityShares)
                    .HasForeignKey(e => e.TenancyId)
                    .OnDelete(DeleteBehavior.NoAction);

                // ElectricityShare -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.ElectricityShares)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== INVOICE ====================
            modelBuilder.Entity<Invoice>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Period).HasMaxLength(7).IsRequired();
                entity.Property(e => e.RentAmount).IsRequired();
                entity.Property(e => e.ElectricityAmount).IsRequired();
                entity.Property(e => e.Total).IsRequired();
                entity.Property(e => e.DueDate).IsRequired();
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Invoice -> Tenancy (CASCADE - natural ownership)
                entity.HasOne(e => e.Tenancy)
                    .WithMany(t => t.Invoices)
                    .HasForeignKey(e => e.TenancyId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Invoice -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Invoices)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== PAYMENT ====================
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Amount).IsRequired();
                entity.Property(e => e.Method).HasMaxLength(50).IsRequired();
                entity.Property(e => e.GatewayOrderId).HasMaxLength(100);
                entity.Property(e => e.GatewayPaymentId).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("pending").IsRequired();
                entity.Property(e => e.ReceiptUrl).HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Payment -> Invoice (CASCADE - natural ownership)
                entity.HasOne(e => e.Invoice)
                    .WithMany(i => i.Payments)
                    .HasForeignKey(e => e.InvoiceId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Payment -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Payments)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== COMPLAINT ====================
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Category).HasMaxLength(100).IsRequired();
                entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
                entity.Property(e => e.PhotoUrl).HasMaxLength(500);
                entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("new").IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // Complaint -> Tenancy (CASCADE - natural ownership)
                entity.HasOne(e => e.Tenancy)
                    .WithMany(t => t.Complaints)
                    .HasForeignKey(e => e.TenancyId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Complaint -> Room (CASCADE - natural ownership from Room)
                entity.HasOne(e => e.Room)
                    .WithMany(r => r.Complaints)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Complaint -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.Complaints)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);

                // Complaint -> User (AssignedTo) (RESTRICT - audit/assignment reference)
                entity.HasOne(e => e.AssignedToUser)
                    .WithMany(u => u.ComplaintsAssigned)
                    .HasForeignKey(e => e.AssignedTo)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);
            });

            // ==================== COMPLAINT UPDATE ====================
            modelBuilder.Entity<ComplaintUpdate>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasMaxLength(20).IsRequired();
                entity.Property(e => e.Note).IsRequired();
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // ComplaintUpdate -> Complaint (CASCADE - natural ownership)
                entity.HasOne(e => e.Complaint)
                    .WithMany(c => c.Updates)
                    .HasForeignKey(e => e.ComplaintId)
                    .OnDelete(DeleteBehavior.Cascade);

                // ComplaintUpdate -> User (ByUser) (RESTRICT - audit reference)
                entity.HasOne(e => e.ByUser)
                    .WithMany(u => u.ComplaintUpdates)
                    .HasForeignKey(e => e.ByUserId)
                    .OnDelete(DeleteBehavior.Restrict);

                // ComplaintUpdate -> Pg (NO ACTION - redundant direct reference to prevent multiple cascade paths)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.ComplaintUpdates)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            // ==================== VACANCY SHARE ====================
            modelBuilder.Entity<VacancyShare>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PublicSlug).HasMaxLength(255).IsRequired();
                entity.HasIndex(e => e.PublicSlug).IsUnique();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

                // VacancyShare -> Pg (CASCADE - natural ownership)
                entity.HasOne(e => e.Pg)
                    .WithMany(p => p.VacancyShares)
                    .HasForeignKey(e => e.PgId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
