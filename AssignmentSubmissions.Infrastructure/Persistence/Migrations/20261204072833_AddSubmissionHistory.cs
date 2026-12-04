using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AssignmentSubmissions.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddSubmissionHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SubmissionHistoryEvents",
                columns: table => new
                {
                    SubmissionHistoryEventId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SubmissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EventType = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                    TimestampUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SubmissionHistoryEvents", x => x.SubmissionHistoryEventId);
                    table.ForeignKey(
                        name: "FK_SubmissionHistoryEvents_Submissions_SubmissionId",
                        column: x => x.SubmissionId,
                        principalTable: "Submissions",
                        principalColumn: "SubmissionId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.Sql(
                """
                INSERT INTO [SubmissionHistoryEvents]
                    ([SubmissionHistoryEventId], [SubmissionId], [EventType], [TimestampUtc], [Description])
                SELECT
                    NEWID(),
                    [SubmissionId],
                    N'Submitted',
                    [SubmittedAtUtc],
                    N'Submission submitted.'
                FROM [Submissions]
                WHERE [SubmittedAtUtc] IS NOT NULL;
                """);

            migrationBuilder.CreateIndex(
                name: "IX_SubmissionHistoryEvents_SubmissionId_TimestampUtc",
                table: "SubmissionHistoryEvents",
                columns: new[] { "SubmissionId", "TimestampUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SubmissionHistoryEvents");
        }
    }
}
