using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<AnalysisRequest> AnalysisRequests => Set<AnalysisRequest>();
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<AppRole> Roles => Set<AppRole>();
    public DbSet<RequestStatus> RequestStatuses => Set<RequestStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Справочник ролей
        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.ToTable("roles");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(x => x.Name)
                .IsUnique()
                .HasDatabaseName("roles_name_key");

            entity.HasData(
                new AppRole { Id = 1, Name = "Marketer" },
                new AppRole { Id = 2, Name = "AnalyticsLead" },
                new AppRole { Id = 3, Name = "Analyst" }
            );
        });

        // Справочник статусов заявок
        modelBuilder.Entity<RequestStatus>(entity =>
        {
            entity.ToTable("request_statuses");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Code)
                .HasColumnName("code")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.DisplayName)
                .HasColumnName("display_name")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasIndex(x => x.Code)
                .IsUnique()
                .HasDatabaseName("request_statuses_code_key");

            entity.HasData(
                new RequestStatus
                {
                    Id = 1,
                    Code = "New",
                    DisplayName = "Новая"
                },
                new RequestStatus
                {
                    Id = 2,
                    Code = "InProgress",
                    DisplayName = "В работе"
                },
                new RequestStatus
                {
                    Id = 3,
                    Code = "Closed",
                    DisplayName = "Завершена"
                },
                new RequestStatus
                {
                    Id = 4,
                    Code = "Cancelled",
                    DisplayName = "Отменена"
                }
            );
        });

        // Пользователи
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.FullName)
                .HasColumnName("full_name")
                .HasMaxLength(150)
                .IsRequired();

            entity.Property(x => x.Login)
                .HasColumnName("login")
                .HasMaxLength(50)
                .IsRequired();

            entity.HasIndex(x => x.Login)
                .IsUnique()
                .HasDatabaseName("users_login_key");

            entity.Property(x => x.PasswordHash)
                .HasColumnName("password_hash")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.RoleId)
                .HasColumnName("role_id")
                .IsRequired();

            entity.HasIndex(x => x.RoleId)
                .HasDatabaseName("users_role_id_idx");

            entity.HasOne(x => x.RoleNavigation)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new AppUser
                {
                    Id = 1,
                    FullName = "Иван Петров",
                    Login = "marketer",
                    PasswordHash = "",
                    RoleId = 1
                },
                new AppUser
                {
                    Id = 2,
                    FullName = "Алексей Смирнов",
                    Login = "lead",
                    PasswordHash = "",
                    RoleId = 2
                },
                new AppUser
                {
                    Id = 3,
                    FullName = "Дмитрий Иванов",
                    Login = "analyst",
                    PasswordHash = "",
                    RoleId = 3
                },
                new AppUser
                {
                    Id = 4,
                    FullName = "Елена Орлова",
                    Login = "analyst2",
                    PasswordHash = "",
                    RoleId = 3
                }
            );
        });

        // Рекламные кампании
        modelBuilder.Entity<Campaign>(entity =>
        {
            entity.ToTable("campaigns");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(150)
                .IsRequired();

            entity.HasAlternateKey(x => x.Name)
                .HasName("campaigns_name_key");

            entity.HasData(
                new Campaign { Id = 1, Name = "Осенняя рекламная кампания" },
                new Campaign { Id = 2, Name = "Продвижение новых фильмов" }
            );
        });

        // Заявки
        modelBuilder.Entity<AnalysisRequest>(entity =>
        {
            entity.ToTable("analysis_requests", table =>
            {
                table.HasCheckConstraint(
                    "analysis_requests_title_check",
                    "char_length(title) BETWEEN 5 AND 80"
                );

                table.HasCheckConstraint(
                    "analysis_requests_description_check",
                    "char_length(description) BETWEEN 10 AND 500"
                );
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id)
                .HasColumnName("id")
                .ValueGeneratedOnAdd();

            entity.Property(x => x.Number)
                .HasColumnName("number")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasAlternateKey(x => x.Number)
                .HasName("analysis_requests_number_key");

            entity.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.CampaignId)
                .HasColumnName("campaign_id");

            entity.Property(x => x.StatusId)
                .HasColumnName("status_id")
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(x => x.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.HasIndex(x => x.StatusId)
                .HasDatabaseName("analysis_requests_status_id_idx");

            entity.HasIndex(x => x.CampaignId)
                .HasDatabaseName("analysis_requests_campaign_id_idx");

            entity.HasOne(x => x.StatusNavigation)
                .WithMany(x => x.AnalysisRequests)
                .HasForeignKey(x => x.StatusId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Campaign)
                .WithMany(x => x.AnalysisRequests)
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedRequests)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AssigneeUser)
                .WithMany(x => x.AssignedRequests)
                .HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}