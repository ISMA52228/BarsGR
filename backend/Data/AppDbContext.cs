using BarsGR.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BarsGR.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<CreditProduct> CreditProducts => Set<CreditProduct>();
    public DbSet<CreditRiskRequest> CreditRiskRequests => Set<CreditRiskRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
            entity.Property(x => x.Login).HasColumnName("login").HasMaxLength(80).IsRequired();
            entity.Property(x => x.Role).HasColumnName("role").HasMaxLength(40).HasDefaultValue(AppRoles.CreditAnalyst).IsRequired();
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
            entity.HasIndex(x => x.Login).IsUnique();
            entity.HasData(
                new User { Id = 1, Name = "Алексей Смирнов", Login = "dispatcher", Role = AppRoles.CreditManager, PasswordHash = "CONFIGURE_WITH_USER_SECRETS" },
                new User { Id = 2, Name = "Мария Иванова", Login = "engineer", Role = AppRoles.CreditAnalyst, PasswordHash = "CONFIGURE_WITH_USER_SECRETS" });
        });

        modelBuilder.Entity<CreditProduct>(entity =>
        {
            entity.ToTable("credit_products");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique();
            entity.HasData(
                new CreditProduct { Id = 1, Name = "Потребительский кредит" },
                new CreditProduct { Id = 2, Name = "Автокредит" });
        });

        modelBuilder.Entity<CreditRiskRequest>(entity =>
        {
            entity.ToTable("credit_risk_requests", table =>
            {
                table.HasCheckConstraint("ck_credit_risk_requests_title_length", "char_length(title) BETWEEN 5 AND 80");
                table.HasCheckConstraint("ck_credit_risk_requests_description_length", "char_length(description) BETWEEN 10 AND 500");
                table.HasCheckConstraint("ck_credit_risk_requests_status", "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
            entity.Property(x => x.Number).HasColumnName("number").HasMaxLength(30).IsRequired();
            entity.HasIndex(x => x.Number).IsUnique();
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            entity.Property(x => x.CreditProductId).HasColumnName("credit_product_id").IsRequired();
            entity.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()");
            entity.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id").IsRequired();
            entity.Property(x => x.AssigneeId).HasColumnName("assignee_id");
            entity.HasIndex(x => x.Status).HasDatabaseName("credit_risk_requests_status_idx");
            entity.HasIndex(x => x.CreditProductId).HasDatabaseName("credit_risk_requests_credit_product_id_idx");
            entity.HasOne(x => x.CreditProduct).WithMany(x => x.Requests).HasForeignKey(x => x.CreditProductId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.CreatedByUser).WithMany(x => x.CreatedRequests).HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Assignee).WithMany(x => x.AssignedRequests).HasForeignKey(x => x.AssigneeId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
