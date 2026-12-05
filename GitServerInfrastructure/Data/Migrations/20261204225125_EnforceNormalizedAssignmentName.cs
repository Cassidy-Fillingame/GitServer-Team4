using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GitServerInfrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261204225125_EnforceNormalizedAssignmentName : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "NormalizedName",
            table: "Assignments",
            type: "character varying(200)",
            maxLength: 200,
            nullable: true);

        migrationBuilder.Sql(
            """
            UPDATE "Assignments"
            SET "NormalizedName" = upper(
                regexp_replace("Name", '^[[:space:]]+|[[:space:]]+$', '', 'g'));
            """);

        migrationBuilder.AlterColumn<string>(
            name: "NormalizedName",
            table: "Assignments",
            type: "character varying(200)",
            maxLength: 200,
            nullable: false,
            oldClrType: typeof(string),
            oldType: "character varying(200)",
            oldMaxLength: 200,
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "UX_Assignments_NormalizedName",
            table: "Assignments",
            column: "NormalizedName",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "UX_Assignments_NormalizedName",
            table: "Assignments");

        migrationBuilder.DropColumn(
            name: "NormalizedName",
            table: "Assignments");
    }
}
