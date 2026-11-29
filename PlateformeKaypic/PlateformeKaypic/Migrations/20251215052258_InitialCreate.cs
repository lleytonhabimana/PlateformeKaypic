using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlateformeKaypic.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Memberships",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Membership = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Quantity = table.Column<long>(type: "bigint", nullable: false),
                    Rate = table.Column<long>(type: "bigint", nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Memberships", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    PlayerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerFName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlayerLName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlayerEmail = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    PlayerGuardianFName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlayerGuardianLName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    PlayerGuardianEmail = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.PlayerId);
                });

            migrationBuilder.CreateTable(
                name: "TeamManagers",
                columns: table => new
                {
                    TmId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TmFName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TmLName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TmEmail = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamManagers", x => x.TmId);
                });

            migrationBuilder.CreateTable(
                name: "TeamSeasons",
                columns: table => new
                {
                    TsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TsStatus = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    TsChatKey = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TsName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSeasons", x => x.TsId);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfilePicture = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    MembershipId = table.Column<int>(type: "int", nullable: true),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_Memberships_MembershipId",
                        column: x => x.MembershipId,
                        principalTable: "Memberships",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "MessagingPersonas",
                columns: table => new
                {
                    MpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    MpStatus = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    MpCategory = table.Column<string>(type: "nvarchar(12)", maxLength: 12, nullable: false),
                    MpEmail = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    MpLName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    MpFName = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingPersonas", x => x.MpId);
                    table.ForeignKey(
                        name: "FK_MessagingPersonas_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TEvents",
                columns: table => new
                {
                    EvId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Debut = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Fin = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Lieu = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    TsId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TEvents", x => x.EvId);
                    table.ForeignKey(
                        name: "FK_TEvents_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChats",
                columns: table => new
                {
                    McId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    McStatus = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    McTitle = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: true),
                    CreatedByMpId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChats", x => x.McId);
                    table.ForeignKey(
                        name: "FK_MessagingChats_MessagingPersonas_CreatedByMpId",
                        column: x => x.CreatedByMpId,
                        principalTable: "MessagingPersonas",
                        principalColumn: "MpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChats_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "News",
                columns: table => new
                {
                    NewsId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    NewsStatus = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    NewsTitle = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    NewsBody = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewsDatePosted = table.Column<DateTime>(type: "datetime2", nullable: false),
                    NewsDateStart = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NewsDateEnd = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NewsMediaCategory = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    NewsMediaUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    NewsAuthorMpId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_News", x => x.NewsId);
                    table.ForeignKey(
                        name: "FK_News_MessagingPersonas_NewsAuthorMpId",
                        column: x => x.NewsAuthorMpId,
                        principalTable: "MessagingPersonas",
                        principalColumn: "MpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_News_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChatPersonas",
                columns: table => new
                {
                    McpId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    McId = table.Column<int>(type: "int", nullable: false),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    MpId = table.Column<int>(type: "int", nullable: false),
                    McpStatus = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AddedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChatPersonas", x => x.McpId);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_MessagingChats_McId",
                        column: x => x.McId,
                        principalTable: "MessagingChats",
                        principalColumn: "McId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_MessagingPersonas_MpId",
                        column: x => x.MpId,
                        principalTable: "MessagingPersonas",
                        principalColumn: "MpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonas_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MessagingMedias",
                columns: table => new
                {
                    McmId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    McId = table.Column<int>(type: "int", nullable: false),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    McmMediaCategory = table.Column<string>(type: "nvarchar(1)", nullable: false),
                    McmUrl = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    CreatedByMpId = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingMedias", x => x.McmId);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_MessagingChats_McId",
                        column: x => x.McId,
                        principalTable: "MessagingChats",
                        principalColumn: "McId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_MessagingPersonas_CreatedByMpId",
                        column: x => x.CreatedByMpId,
                        principalTable: "MessagingPersonas",
                        principalColumn: "MpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingMedias_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MessagingChatPersonaMessages",
                columns: table => new
                {
                    McpmId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    McrId = table.Column<int>(type: "int", nullable: false),
                    TsId = table.Column<int>(type: "int", nullable: false),
                    McpmMessage = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReplyToId = table.Column<long>(type: "bigint", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    EditedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MessagingChatPersonaMessages", x => x.McpmId);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_MessagingChatPersonaMessages_ReplyToId",
                        column: x => x.ReplyToId,
                        principalTable: "MessagingChatPersonaMessages",
                        principalColumn: "McpmId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_MessagingChatPersonas_McrId",
                        column: x => x.McrId,
                        principalTable: "MessagingChatPersonas",
                        principalColumn: "McpId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MessagingChatPersonaMessages_TeamSeasons_TsId",
                        column: x => x.TsId,
                        principalTable: "TeamSeasons",
                        principalColumn: "TsId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_MembershipId",
                table: "AspNetUsers",
                column: "MembershipId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_McrId",
                table: "MessagingChatPersonaMessages",
                column: "McrId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_ReplyToId",
                table: "MessagingChatPersonaMessages",
                column: "ReplyToId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonaMessages_TsId",
                table: "MessagingChatPersonaMessages",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_McId",
                table: "MessagingChatPersonas",
                column: "McId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_MpId",
                table: "MessagingChatPersonas",
                column: "MpId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChatPersonas_TsId",
                table: "MessagingChatPersonas",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChats_CreatedByMpId",
                table: "MessagingChats",
                column: "CreatedByMpId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingChats_TsId",
                table: "MessagingChats",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_CreatedByMpId",
                table: "MessagingMedias",
                column: "CreatedByMpId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_McId",
                table: "MessagingMedias",
                column: "McId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingMedias_TsId",
                table: "MessagingMedias",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_MessagingPersonas_TsId",
                table: "MessagingPersonas",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_News_NewsAuthorMpId",
                table: "News",
                column: "NewsAuthorMpId");

            migrationBuilder.CreateIndex(
                name: "IX_News_TsId",
                table: "News",
                column: "TsId");

            migrationBuilder.CreateIndex(
                name: "IX_TeamManagers_TmEmail",
                table: "TeamManagers",
                column: "TmEmail",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TEvents_TsId",
                table: "TEvents",
                column: "TsId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "MessagingChatPersonaMessages");

            migrationBuilder.DropTable(
                name: "MessagingMedias");

            migrationBuilder.DropTable(
                name: "News");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "TeamManagers");

            migrationBuilder.DropTable(
                name: "TEvents");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "MessagingChatPersonas");

            migrationBuilder.DropTable(
                name: "Memberships");

            migrationBuilder.DropTable(
                name: "MessagingChats");

            migrationBuilder.DropTable(
                name: "MessagingPersonas");

            migrationBuilder.DropTable(
                name: "TeamSeasons");
        }
    }
}
