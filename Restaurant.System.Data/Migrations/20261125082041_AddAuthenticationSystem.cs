using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Restaurant.System.Data.Migrations;

/// <inheritdoc />
public partial class _20261125082041_AddAuthenticationSystem : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddUniqueConstraint(
            name: "AK_Users_UserId",
            table: "Users",
            column: "UserId");

        migrationBuilder.CreateTable(
            name: "AuthenticationSessions",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                RefreshTokenHash = table.Column<byte[]>(type: "bytea", nullable: true),
                CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                RevokedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                LastActivityDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AuthenticationSessions", x => x.Id);
                table.ForeignKey(
                    name: "FK_AuthenticationSessions_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "OpaqueCredentials",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CredentialId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CredentialRecord = table.Column<byte[]>(type: "bytea", nullable: false),
                CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OpaqueCredentials", x => x.Id);
                table.ForeignKey(
                    name: "FK_OpaqueCredentials_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PasskeyCredentials",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PasskeyId = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                CredentialId = table.Column<byte[]>(type: "bytea", nullable: true),
                PublicKey = table.Column<byte[]>(type: "bytea", nullable: true),
                SignCount = table.Column<long>(type: "bigint", nullable: false),
                DisplayName = table.Column<string>(type: "text", nullable: true),
                CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                LastUsedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PasskeyCredentials", x => x.Id);
                table.ForeignKey(
                    name: "FK_PasskeyCredentials_Users_UserId",
                    column: x => x.UserId,
                    principalTable: "Users",
                    principalColumn: "UserId",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Users_UserId",
            table: "Users",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationSessions_RefreshTokenHash",
            table: "AuthenticationSessions",
            column: "RefreshTokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationSessions_SessionId",
            table: "AuthenticationSessions",
            column: "SessionId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AuthenticationSessions_UserId",
            table: "AuthenticationSessions",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_OpaqueCredentials_UserId",
            table: "OpaqueCredentials",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PasskeyCredentials_CredentialId",
            table: "PasskeyCredentials",
            column: "CredentialId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PasskeyCredentials_PasskeyId",
            table: "PasskeyCredentials",
            column: "PasskeyId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_PasskeyCredentials_UserId",
            table: "PasskeyCredentials",
            column: "UserId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AuthenticationSessions");

        migrationBuilder.DropTable(
            name: "OpaqueCredentials");

        migrationBuilder.DropTable(
            name: "PasskeyCredentials");

        migrationBuilder.DropUniqueConstraint(
            name: "AK_Users_UserId",
            table: "Users");

        migrationBuilder.DropIndex(
            name: "IX_Users_UserId",
            table: "Users");
    }
}
