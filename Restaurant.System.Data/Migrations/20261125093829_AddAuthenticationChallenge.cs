using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Restaurant.System.Data.Migrations;

/// <inheritdoc />
public partial class _20261125093829_AddAuthenticationChallenge : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "AaGuid",
            table: "PasskeyCredentials",
            type: "uuid",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "AuthenticationChallenges",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ChallengeId = table.Column<Guid>(type: "uuid", nullable: false),
                Challenge = table.Column<byte[]>(type: "bytea", nullable: false),
                OptionsJson = table.Column<string>(type: "text", nullable: false),
                ChallengeType = table.Column<int>(type: "integer", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ConsumedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuthenticationChallenges", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuthenticationChallenges_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationChallenges_Challenge",
            table: "AuthenticationChallenges",
            column: "Challenge",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationChallenges_ChallengeId",
            table: "AuthenticationChallenges",
            column: "ChallengeId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationChallenges_ExpiresAt",
            table: "AuthenticationChallenges",
            column: "ExpiresAt");

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationChallenges_UserId",
            table: "AuthenticationChallenges",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuthenticationChallenges");

        migrationBuilder.DropColumn(
            name: "AaGuid",
            table: "PasskeyCredentials");
    }
}
