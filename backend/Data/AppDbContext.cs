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

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Пользователи
        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users", table =>
                table.HasCheckConstraint(
                    "users_role_check",
                    "role IN ('Marketer', 'AnalyticsLead', 'Analyst')"
                ));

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

            entity.Property(x => x.Role)
                .HasColumnName("role")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasData(
                new AppUser
                {
                    Id = 1,
                    FullName = "Иван Петров",
                    Login = "marketer",
                    PasswordHash = "",
                    Role = "Marketer"
                },
                new AppUser
                {
                    Id = 2,
                    FullName = "Алексей Смирнов",
                    Login = "lead",
                    PasswordHash = "",
                    Role = "AnalyticsLead"
                },
                new AppUser
                {
                    Id = 3,
                    FullName = "Дмитрий Иванов",
                    Login = "analyst",
                    PasswordHash = "",
                    Role = "Analyst"
                },
                new AppUser
                {
                    Id = 4,
                    FullName = "Елена Орлова",
                    Login = "analyst2",
                    PasswordHash = "",
                    Role = "Analyst"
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

                table.HasCheckConstraint(
                    "analysis_requests_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')"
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

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(x => x.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            // Индексы
            entity.HasIndex(x => x.Status)
                .HasDatabaseName("analysis_requests_status_idx");

            entity.HasIndex(x => x.CampaignId)
                .HasDatabaseName("analysis_requests_campaign_id_idx");

            // Связь с рекламной кампанией
            entity.HasOne(x => x.Campaign)
                .WithMany(x => x.AnalysisRequests)
                .HasForeignKey(x => x.CampaignId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с создателем заявки
            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedRequests)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Связь с назначенным аналитиком
            entity.HasOne(x => x.AssigneeUser)
                .WithMany(x => x.AssignedRequests)
                .HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
