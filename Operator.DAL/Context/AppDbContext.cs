using System.Data.Entity;
using System.ComponentModel.DataAnnotations.Schema;
using Operator.Domain;

namespace Operator.DAL.Context
{
    public partial class AppDbContext : DbContext
    {
        static AppDbContext()
        {
            System.Data.Entity.Database.SetInitializer<AppDbContext>(null);
        }

        public AppDbContext(string nameOrConnectionString) : base(nameOrConnectionString)
        {
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public virtual DbSet<Subscriber> Subscribers { get; set; }
        public virtual DbSet<Tariff> Tariffs { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Subscription> Subscriptions { get; set; }
        public virtual DbSet<Call> Calls { get; set; }
        public virtual DbSet<Entry> Entries { get; set; }

        protected override void OnModelCreating(DbModelBuilder model)
        {
            base.OnModelCreating(model);

            var subscriberMap = model.Entity<Subscriber>();
            subscriberMap.ToTable("Subscribers", "dbo");
            subscriberMap.HasKey(x => x.Id);
            subscriberMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            subscriberMap.Property(x => x.Name).IsRequired().HasMaxLength(150);
            subscriberMap.Property(x => x.Phone).IsRequired().HasMaxLength(20);
            subscriberMap.Property(x => x.Balance).IsConcurrencyToken();

            var tariffMap = model.Entity<Tariff>();
            tariffMap.ToTable("Tariffs", "dbo");
            tariffMap.HasKey(x => x.Id);
            tariffMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            tariffMap.Property(x => x.Name).IsRequired().HasMaxLength(100);

            var userMap = model.Entity<User>();
            userMap.ToTable("Users", "dbo");
            userMap.HasKey(x => x.Id);
            userMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            userMap.Property(x => x.Login).IsRequired().HasMaxLength(64);
            userMap.Property(x => x.PasswordHash).IsRequired().HasMaxLength(255).IsUnicode(false);
            userMap.Property(x => x.Role).IsRequired().HasMaxLength(20);

            var serviceMap = model.Entity<Service>();
            serviceMap.ToTable("Services", "dbo");
            serviceMap.HasKey(x => x.Id);
            serviceMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            serviceMap.Property(x => x.Code).IsRequired().HasMaxLength(30);
            serviceMap.Property(x => x.Name).IsRequired().HasMaxLength(100);

            var subscriptionMap = model.Entity<Subscription>();
            subscriptionMap.ToTable("Subscriptions", "dbo");
            subscriptionMap.HasKey(x => x.Id);
            subscriptionMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            subscriptionMap.Property(x => x.Started).HasColumnType("datetime2").HasPrecision(0);
            subscriptionMap.Property(x => x.Ended).HasColumnType("datetime2").HasPrecision(0);

            var callMap = model.Entity<Call>();
            callMap.ToTable("Calls", "dbo");
            callMap.HasKey(x => x.Id);
            callMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            callMap.Property(x => x.CallerPhone).IsRequired().HasMaxLength(20);
            callMap.Property(x => x.ReceiverPhone).IsRequired().HasMaxLength(20);
            callMap.Property(x => x.Started).HasColumnType("datetime2").HasPrecision(0);

            var entryMap = model.Entity<Entry>();
            entryMap.ToTable("Entries", "dbo");
            entryMap.HasKey(x => x.Id);
            entryMap.Property(x => x.Id).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            entryMap.Property(x => x.Occurred).HasColumnType("datetime2").HasPrecision(0);
            entryMap.Property(x => x.Kind).IsRequired().HasMaxLength(20);
            entryMap.Property(x => x.Note).IsOptional().HasMaxLength(255);

            subscriberMap.HasRequired(x => x.CurrentTariff).WithMany()
                .HasForeignKey(x => x.TariffId).WillCascadeOnDelete(false);
            userMap.HasOptional(x => x.Subscriber).WithMany()
                .HasForeignKey(x => x.SubscriberId).WillCascadeOnDelete(false);
            subscriptionMap.HasRequired(x => x.Subscriber).WithMany()
                .HasForeignKey(x => x.SubscriberId).WillCascadeOnDelete(false);
            subscriptionMap.HasRequired(x => x.Service).WithMany(x => x.Subscriptions)
                .HasForeignKey(x => x.ServiceId).WillCascadeOnDelete(false);
            callMap.HasRequired(x => x.Caller).WithMany()
                .HasForeignKey(x => x.CallerId).WillCascadeOnDelete(false);
            callMap.HasOptional(x => x.Receiver).WithMany()
                .HasForeignKey(x => x.ReceiverId).WillCascadeOnDelete(false);
            callMap.HasRequired(x => x.BilledTariff).WithMany()
                .HasForeignKey(x => x.TariffId).WillCascadeOnDelete(false);
            entryMap.HasRequired(x => x.Subscriber).WithMany()
                .HasForeignKey(x => x.SubscriberId).WillCascadeOnDelete(false);
        }
    }
}
