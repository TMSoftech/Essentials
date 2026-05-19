using Essentials.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Essentials.Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<UserMaster> users { get; set; }
        public DbSet<RoleMaster> roles { get; set; }
        public DbSet<UserRoles> userroles { get; set; }
        public DbSet<StateMaster> states { get; set; }
        public DbSet<BankMaster> banks { get; set; }
        public DbSet<DataCenterMaster> datacenters { get; set; }
        public DbSet<EnvironmentMaster> environments { get; set; }
        public DbSet<ServiceMaster> services { get; set; }
        public DbSet<BankInfrastructure> bankinfrastructures { get; set; }
        public DbSet<ServerDetails> servers { get; set; }
        public DbSet<BankServices> bankservices { get; set; }
        public DbSet<ServiceDependencies> servicedependencies { get; set; }
        public DbSet<AuditLog> auditlogs { get; set; }

        public override int SaveChanges()
        {
            ConvertDateTimesToUtc();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ConvertDateTimesToUtc();
            return base.SaveChangesAsync(cancellationToken);
        }

        private void ConvertDateTimesToUtc()
        {
            var entries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in entries)
            {
                foreach (var property in entry.Properties)
                {
                    if (property.CurrentValue is DateTime dateTime)
                    {
                        if (dateTime.Kind == DateTimeKind.Unspecified)
                        {
                            property.CurrentValue = DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
                        }
                        else if (dateTime.Kind == DateTimeKind.Local)
                        {
                            property.CurrentValue = dateTime.ToUniversalTime();
                        }
                    }
                }
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User and Role relationship
            modelBuilder.Entity<UserRoles>()
                .HasOne(ur => ur.user)
                .WithMany(u => u.userroles)
                .HasForeignKey(ur => ur.userid)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<UserRoles>()
                .HasOne(ur => ur.role)
                .WithMany(r => r.userroles)
                .HasForeignKey(ur => ur.roleid)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Bank and State relationship
            modelBuilder.Entity<BankMaster>()
                .HasOne(b => b.state)
                .WithMany(s => s.banks)
                .HasForeignKey(b => b.stateid)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure DataCenter and State relationship
            modelBuilder.Entity<DataCenterMaster>()
                .HasOne(dc => dc.state)
                .WithMany(s => s.datacenters)
                .HasForeignKey(dc => dc.stateid)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure BankInfrastructure relationships
            modelBuilder.Entity<BankInfrastructure>()
                .HasOne(bi => bi.bank)
                .WithMany(b => b.infrastructure)
                .HasForeignKey(bi => bi.bankid)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BankInfrastructure>()
                .HasOne(bi => bi.datacenter)
                .WithMany(dc => dc.bankinfrastructures)
                .HasForeignKey(bi => bi.datacenterid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BankInfrastructure>()
                .HasOne(bi => bi.environment)
                .WithMany(e => e.bankinfrastructures)
                .HasForeignKey(bi => bi.environmentid)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure ServerDetails relationships
            modelBuilder.Entity<ServerDetails>()
                .HasOne(s => s.bank)
                .WithMany(b => b.servers)
                .HasForeignKey(s => s.bankid)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ServerDetails>()
                .HasOne(s => s.infrastructure)
                .WithMany(i => i.servers)
                .HasForeignKey(s => s.infraid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServerDetails>()
                .HasOne(s => s.environment)
                .WithMany(e => e.servers)
                .HasForeignKey(s => s.environmentid)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure BankServices relationships
            modelBuilder.Entity<BankServices>()
                .HasOne(bs => bs.bank)
                .WithMany(b => b.services)
                .HasForeignKey(bs => bs.bankid)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BankServices>()
                .HasOne(bs => bs.server)
                .WithMany(s => s.services)
                .HasForeignKey(bs => bs.serverid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BankServices>()
                .HasOne(bs => bs.service)
                .WithMany(s => s.bankservices)
                .HasForeignKey(bs => bs.serviceid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BankServices>()
                .HasOne(bs => bs.environment)
                .WithMany(e => e.services)
                .HasForeignKey(bs => bs.environmentid)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure ServiceDependencies self-referencing relationships
            modelBuilder.Entity<ServiceDependencies>()
                .HasOne(sd => sd.service)
                .WithMany(s => s.dependencies)
                .HasForeignKey(sd => sd.serviceid)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ServiceDependencies>()
                .HasOne(sd => sd.dependentservice)
                .WithMany(s => s.dependentservices)
                .HasForeignKey(sd => sd.dependentserviceid)
                .OnDelete(DeleteBehavior.Restrict);

            // Add unique constraints
            modelBuilder.Entity<UserMaster>()
                .HasIndex(u => u.username)
                .IsUnique();

            modelBuilder.Entity<UserMaster>()
                .HasIndex(u => u.email)
                .IsUnique();

            modelBuilder.Entity<RoleMaster>()
                .HasIndex(r => r.rolename)
                .IsUnique();

            modelBuilder.Entity<StateMaster>()
                .HasIndex(s => s.statecode)
                .IsUnique();

            modelBuilder.Entity<BankMaster>()
                .HasIndex(b => b.bankcode)
                .IsUnique();

            modelBuilder.Entity<DataCenterMaster>()
                .HasIndex(dc => dc.datacentercode)
                .IsUnique();

            modelBuilder.Entity<EnvironmentMaster>()
                .HasIndex(e => e.environmentcode)
                .IsUnique();

            modelBuilder.Entity<ServiceMaster>()
                .HasIndex(s => s.servicecode)
                .IsUnique();

            // Configure indexes for performance
            modelBuilder.Entity<BankMaster>()
                .HasIndex(b => new { b.stateid, b.isactive });

            modelBuilder.Entity<ServerDetails>()
                .HasIndex(s => new { s.bankid, s.environmentid, s.isactive });

            modelBuilder.Entity<BankServices>()
                .HasIndex(bs => new { bs.bankid, bs.serviceid, bs.environmentid });

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => new { a.userid, a.actiondate });

            modelBuilder.Entity<AuditLog>()
                .HasIndex(a => a.tablename);
        }
    }
}
