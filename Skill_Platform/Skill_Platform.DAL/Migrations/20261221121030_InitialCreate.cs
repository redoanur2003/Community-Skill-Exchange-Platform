using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Skill_Platform.DAL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    password = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    role = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    createAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "skillCategories",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_skillCategories", x => x.Id);
                    table.ForeignKey(
                        name: "FK_skillCategories_users_userId",
                        column: x => x.userId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserProfiles",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fullName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProfileImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    bio = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    phoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    education = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    experience = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserProfiles", x => x.id);
                    table.ForeignKey(
                        name: "FK_UserProfiles_users_userId",
                        column: x => x.userId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "skills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    skillName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    categoryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_skills", x => x.id);
                    table.ForeignKey(
                        name: "FK_skills_skillCategories_categoryId",
                        column: x => x.categoryId,
                        principalTable: "skillCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_skills_users_userId",
                        column: x => x.userId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learningRequests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    skillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    desiredLevel = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<int>(type: "int", nullable: false),
                    moderationStatus = table.Column<int>(type: "int", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learningRequests", x => x.id);
                    table.ForeignKey(
                        name: "FK_learningRequests_skills_skillId",
                        column: x => x.skillId,
                        principalTable: "skills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learningRequests_users_userId",
                        column: x => x.userId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "offerSkills",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    level = table.Column<int>(type: "int", nullable: false),
                    isAvailable = table.Column<bool>(type: "bit", nullable: false),
                    moderationStatus = table.Column<int>(type: "int", nullable: false),
                    isDeleted = table.Column<bool>(type: "bit", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    skillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_offerSkills", x => x.id);
                    table.ForeignKey(
                        name: "FK_offerSkills_skills_skillId",
                        column: x => x.skillId,
                        principalTable: "skills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_offerSkills_users_userId",
                        column: x => x.userId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "exchangeRequests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    requesterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    recipientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    learningRequestId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    skillOfferingId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    requestedSkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    lequestedSkillid = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    offeredSkillId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    createdAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    respondedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exchangeRequests", x => x.id);
                    table.ForeignKey(
                        name: "FK_exchangeRequests_learningRequests_learningRequestId",
                        column: x => x.learningRequestId,
                        principalTable: "learningRequests",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_exchangeRequests_offerSkills_skillOfferingId",
                        column: x => x.skillOfferingId,
                        principalTable: "offerSkills",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_exchangeRequests_skills_lequestedSkillid",
                        column: x => x.lequestedSkillid,
                        principalTable: "skills",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_exchangeRequests_skills_offeredSkillId",
                        column: x => x.offeredSkillId,
                        principalTable: "skills",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_exchangeRequests_users_recipientId",
                        column: x => x.recipientId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_exchangeRequests_users_requesterId",
                        column: x => x.requesterId,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_learningRequestId",
                table: "exchangeRequests",
                column: "learningRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_lequestedSkillid",
                table: "exchangeRequests",
                column: "lequestedSkillid");

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_offeredSkillId",
                table: "exchangeRequests",
                column: "offeredSkillId");

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_recipientId",
                table: "exchangeRequests",
                column: "recipientId");

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_requesterId",
                table: "exchangeRequests",
                column: "requesterId");

            migrationBuilder.CreateIndex(
                name: "IX_exchangeRequests_skillOfferingId",
                table: "exchangeRequests",
                column: "skillOfferingId");

            migrationBuilder.CreateIndex(
                name: "IX_learningRequests_skillId",
                table: "learningRequests",
                column: "skillId");

            migrationBuilder.CreateIndex(
                name: "IX_learningRequests_userId",
                table: "learningRequests",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_offerSkills_skillId",
                table: "offerSkills",
                column: "skillId");

            migrationBuilder.CreateIndex(
                name: "IX_offerSkills_userId",
                table: "offerSkills",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_skillCategories_userId",
                table: "skillCategories",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_skills_categoryId",
                table: "skills",
                column: "categoryId");

            migrationBuilder.CreateIndex(
                name: "IX_skills_userId",
                table: "skills",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_UserProfiles_userId",
                table: "UserProfiles",
                column: "userId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "exchangeRequests");

            migrationBuilder.DropTable(
                name: "UserProfiles");

            migrationBuilder.DropTable(
                name: "learningRequests");

            migrationBuilder.DropTable(
                name: "offerSkills");

            migrationBuilder.DropTable(
                name: "skills");

            migrationBuilder.DropTable(
                name: "skillCategories");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
