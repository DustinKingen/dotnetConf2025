using Microsoft.EntityFrameworkCore;

namespace AuthServer.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Account> Accounts {get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<AccountXUser> AccountXUsers { get; set; }
    public DbSet<InternalUser> InternalUsers { get; set; }
    public DbSet<Permission> Permissions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // dbo.Account
        modelBuilder.Entity<Account>(eb =>
        {
            eb.ToTable("Account", "dbo", t => t.ExcludeFromMigrations());
            eb.HasKey(x => x.Id).HasName("PK_dbo_Account_Id");
            eb.Property(x => x.Id).ValueGeneratedOnAdd();
            eb.Property(x => x.BusinessCode)
                .IsRequired()
                .HasMaxLength(5)
                .IsFixedLength()
                .IsUnicode(false); // CHAR(5)
        });

        // dbo.[User]
        modelBuilder.Entity<User>(eb =>
        {
            eb.ToTable("User", "dbo", t => t.ExcludeFromMigrations()); // square brackets not needed here; EF will quote
            eb.HasKey(x => x.Id).HasName("PK_dbo_User_Id");
            eb.Property(x => x.Id).ValueGeneratedOnAdd();

            eb.Property(x => x.Username).IsRequired().HasMaxLength(50);
            eb.Property(x => x.EmailAddress).IsRequired().HasMaxLength(50);
            eb.Property(x => x.Company).IsRequired().HasMaxLength(50);
            eb.Property(x => x.LastLoginDt).IsRequired(); // DATETIME
        });

        // dbo.AccountXUser (join)
        modelBuilder.Entity<AccountXUser>(eb =>
        {
            eb.ToTable("AccountXUser", "dbo", t => t.ExcludeFromMigrations());
            eb.HasKey(x => new { x.AccountId, x.UserId })
              .HasName("PK_dbo_AccountXUser_AccountId_UserId");

            eb.HasOne(x => x.Account)
              .WithMany(a => a.AccountXUsers)
              .HasForeignKey(x => x.AccountId)
              .HasConstraintName("FK_dbo_AccountXUser_AccountId_dbo_Account_Id");

            eb.HasOne(x => x.User)
              .WithMany(u => u.AccountXUsers)
              .HasForeignKey(x => x.UserId)
              .HasConstraintName("FK_dbo_AccountXUser_UserId_dbo_User_Id");
        });

        // Configure many-to-many convenience navigations using the same join entity
        modelBuilder.Entity<Account>()
            .HasMany(a => a.Users)
            .WithMany(u => u.Accounts)
            .UsingEntity<AccountXUser>(
                right => right
                    .HasOne(j => j.User)
                    .WithMany(u => u.AccountXUsers)
                    .HasForeignKey(j => j.UserId)
                    .HasConstraintName("FK_dbo_AccountXUser_UserId_dbo_User_Id"),
                left => left
                    .HasOne(j => j.Account)
                    .WithMany(a => a.AccountXUsers)
                    .HasForeignKey(j => j.AccountId)
                    .HasConstraintName("FK_dbo_AccountXUser_AccountId_dbo_Account_Id"),
                j =>
                {
                    j.ToTable("AccountXUser", "dbo", t => t.ExcludeFromMigrations());
                    j.HasKey(x => new { x.AccountId, x.UserId })
                     .HasName("PK_dbo_AccountXUser_AccountId_UserId");
                });

        // dbo.InternalUser
        modelBuilder.Entity<InternalUser>(eb =>
        {
            eb.ToTable("InternalUser", "dbo", t => t.ExcludeFromMigrations());
            eb.HasKey(x => new { x.Username, x.Company })
              .HasName("PK_dbo_InternalUser_Username_Company");
            eb.Property(x => x.Username).IsRequired().HasMaxLength(50);
            eb.Property(x => x.Company).IsRequired().HasMaxLength(50);
        });

        // dbo.Permission
        modelBuilder.Entity<Permission>(eb =>
        {
            eb.ToTable("Permission", "dbo", t => t.ExcludeFromMigrations());
            eb.HasKey(x => new { x.Username, x.PermissionName })
              .HasName("PK_dbo_Permission_Username_Permission");

            eb.Property(x => x.Username).IsRequired().HasMaxLength(50);
            eb.Property(x => x.PermissionName)
              .HasColumnName("Permission")
              .IsRequired()
              .HasMaxLength(50);
        });
    }
}

public sealed class Account
{
    public int Id { get; set; }
    public string BusinessCode { get; set; }

    public ICollection<AccountXUser> AccountXUsers { get; set; } = new HashSet<AccountXUser>();
    public ICollection<User> Users { get; set; } = new HashSet<User>(); // many-to-many convenience
}

public sealed class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string EmailAddress { get; set; } = null!;
    public string Company { get; set; } = null!;
    public DateTime LastLoginDt { get; set; }

    public ICollection<AccountXUser> AccountXUsers { get; set; } = new HashSet<AccountXUser>();
    public ICollection<Account> Accounts { get; set; } = new HashSet<Account>(); // many-to-many convenience
}

public sealed class AccountXUser
{
    public int AccountId { get; set; }
    public int UserId { get; set; }

    public Account Account { get; set; }
    public User User { get; set; }
}

public sealed class InternalUser
{
    public string Username { get; set; }
    public string Company { get; set; }
}

public sealed class Permission
{
    public string Username { get; set; }
    public string PermissionName { get; set; }
}