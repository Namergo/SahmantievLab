using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeRolesAndStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "roles",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    name = table.Column<string>(
                        type: "character varying(30)",
                        maxLength: 30,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_roles", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "request_statuses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn
                        ),
                    code = table.Column<string>(
                        type: "character varying(20)",
                        maxLength: 20,
                        nullable: false),
                    display_name = table.Column<string>(
                        type: "character varying(30)",
                        maxLength: 30,
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_request_statuses", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "roles",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Marketer" },
                    { 2, "AnalyticsLead" },
                    { 3, "Analyst" }
                });

            migrationBuilder.InsertData(
                table: "request_statuses",
                columns: new[] { "id", "code", "display_name" },
                values: new object[,]
                {
                    { 1, "New", "Новая" },
                    { 2, "InProgress", "В работе" },
                    { 3, "Closed", "Завершена" },
                    { 4, "Cancelled", "Отменена" }
                });

            migrationBuilder.AddColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status_id",
                table: "analysis_requests",
                type: "integer",
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE users
                SET role_id = CASE role
                    WHEN 'Marketer' THEN 1
                    WHEN 'AnalyticsLead' THEN 2
                    WHEN 'Analyst' THEN 3
                    ELSE NULL
                END;
            ");

            migrationBuilder.Sql(@"
                UPDATE analysis_requests
                SET status_id = CASE status
                    WHEN 'New' THEN 1
                    WHEN 'InProgress' THEN 2
                    WHEN 'Closed' THEN 3
                    WHEN 'Cancelled' THEN 4
                    ELSE NULL
                END;
            ");

            migrationBuilder.AlterColumn<int>(
                name: "role_id",
                table: "users",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "status_id",
                table: "analysis_requests",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.DropCheckConstraint(
                name: "users_role_check",
                table: "users");

            migrationBuilder.DropCheckConstraint(
                name: "analysis_requests_status_check",
                table: "analysis_requests");

            migrationBuilder.DropIndex(
                name: "analysis_requests_status_idx",
                table: "analysis_requests");

            migrationBuilder.DropColumn(
                name: "role",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status",
                table: "analysis_requests");

            migrationBuilder.CreateIndex(
                name: "roles_name_key",
                table: "roles",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "request_statuses_code_key",
                table: "request_statuses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "users_role_id_idx",
                table: "users",
                column: "role_id");

            migrationBuilder.CreateIndex(
                name: "analysis_requests_status_id_idx",
                table: "analysis_requests",
                column: "status_id");

            migrationBuilder.AddForeignKey(
                name: "FK_users_roles_role_id",
                table: "users",
                column: "role_id",
                principalTable: "roles",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_analysis_requests_request_statuses_status_id",
                table: "analysis_requests",
                column: "status_id",
                principalTable: "request_statuses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_users_roles_role_id",
                table: "users");

            migrationBuilder.DropForeignKey(
                name: "FK_analysis_requests_request_statuses_status_id",
                table: "analysis_requests");

            migrationBuilder.DropIndex(
                name: "users_role_id_idx",
                table: "users");

            migrationBuilder.DropIndex(
                name: "analysis_requests_status_id_idx",
                table: "analysis_requests");

            migrationBuilder.AddColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "analysis_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.Sql(@"
                UPDATE users
                SET role = CASE role_id
                    WHEN 1 THEN 'Marketer'
                    WHEN 2 THEN 'AnalyticsLead'
                    WHEN 3 THEN 'Analyst'
                    ELSE NULL
                END;
            ");

            migrationBuilder.Sql(@"
                UPDATE analysis_requests
                SET status = CASE status_id
                    WHEN 1 THEN 'New'
                    WHEN 2 THEN 'InProgress'
                    WHEN 3 THEN 'Closed'
                    WHEN 4 THEN 'Cancelled'
                    ELSE NULL
                END;
            ");

            migrationBuilder.AlterColumn<string>(
                name: "role",
                table: "users",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "status",
                table: "analysis_requests",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "role_id",
                table: "users");

            migrationBuilder.DropColumn(
                name: "status_id",
                table: "analysis_requests");

            migrationBuilder.DropTable(
                name: "request_statuses");

            migrationBuilder.DropTable(
                name: "roles");

            migrationBuilder.AddCheckConstraint(
                name: "users_role_check",
                table: "users",
                sql: "role IN ('Marketer', 'AnalyticsLead', 'Analyst')");

            migrationBuilder.AddCheckConstraint(
                name: "analysis_requests_status_check",
                table: "analysis_requests",
                sql: "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");

            migrationBuilder.CreateIndex(
                name: "analysis_requests_status_idx",
                table: "analysis_requests",
                column: "status");
        }
    }
}
