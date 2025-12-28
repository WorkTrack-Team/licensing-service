using System;
using Ardalis.GuardClauses;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Licensing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        private static readonly string[] FeaturesPlanKeyColumns = { "plan_id", "key" };
        private static readonly string[] TenantLicensesTenantStatusColumns = { "tenant_id", "status" };

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            Guard.Against.Null(migrationBuilder);
            migrationBuilder.CreateTable(
                name: "plans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plans", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tenant_licenses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tenant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<int>(type: "integer", nullable: false),
                    trial_ends_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    expires_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenant_licenses", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "features",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    limit = table.Column<int>(type: "integer", nullable: true),
                    is_unlimited = table.Column<bool>(type: "boolean", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_features", x => x.id);
                    table.ForeignKey(
                        name: "FK_features_plans_plan_id",
                        column: x => x.plan_id,
                        principalTable: "plans",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "idx_features_key",
                table: "features",
                column: "key");

            migrationBuilder.CreateIndex(
                name: "idx_features_plan_id",
                table: "features",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "idx_features_plan_key_unique",
                table: "features",
                columns: FeaturesPlanKeyColumns,
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_plans_is_active",
                table: "plans",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "idx_plans_name",
                table: "plans",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "idx_tenant_licenses_plan_id",
                table: "tenant_licenses",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "idx_tenant_licenses_status",
                table: "tenant_licenses",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "idx_tenant_licenses_tenant_id",
                table: "tenant_licenses",
                column: "tenant_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "idx_tenant_licenses_tenant_status",
                table: "tenant_licenses",
                columns: TenantLicensesTenantStatusColumns);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            Guard.Against.Null(migrationBuilder);
            migrationBuilder.DropTable(
                name: "features");

            migrationBuilder.DropTable(
                name: "tenant_licenses");

            migrationBuilder.DropTable(
                name: "plans");
        }
    }
}
