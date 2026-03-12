using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPAM_CIT_CAS_DB.Migrations
{
    /// <inheritdoc />
    public partial class InitialCASMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "CoreAcademicService");

            migrationBuilder.CreateTable(
                name: "Batches",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    EndDate = table.Column<DateTime>(type: "datetime2(3)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Batches", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Practices",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Practices", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PracticeOwners",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PracticeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticeOwners", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PracticeOwners_Practices_Id",
                        column: x => x.Id,
                        principalSchema: "CoreAcademicService",
                        principalTable: "Practices",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SMEs",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    PracticeId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMEs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SMEs_Practices_PracticeId",
                        column: x => x.PracticeId,
                        principalSchema: "CoreAcademicService",
                        principalTable: "Practices",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PracticeGroups",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BatchId = table.Column<int>(type: "int", nullable: false),
                    PracticeId = table.Column<int>(type: "int", nullable: false),
                    SMEId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PracticeGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PracticeGroups_Batches_BatchId",
                        column: x => x.BatchId,
                        principalSchema: "CoreAcademicService",
                        principalTable: "Batches",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PracticeGroups_Practices_PracticeId",
                        column: x => x.PracticeId,
                        principalSchema: "CoreAcademicService",
                        principalTable: "Practices",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PracticeGroups_SMEs_SMEId",
                        column: x => x.SMEId,
                        principalSchema: "CoreAcademicService",
                        principalTable: "SMEs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Trainees",
                schema: "CoreAcademicService",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PracticeGroupId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false, defaultValueSql: "SYSUTCDATETIME()"),
                    ModifiedBy = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainees_PracticeGroups_PracticeGroupId",
                        column: x => x.PracticeGroupId,
                        principalSchema: "CoreAcademicService",
                        principalTable: "PracticeGroups",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Batches_Name",
                schema: "CoreAcademicService",
                table: "Batches",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeGroups_BatchId",
                schema: "CoreAcademicService",
                table: "PracticeGroups",
                column: "BatchId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeGroups_Name",
                schema: "CoreAcademicService",
                table: "PracticeGroups",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeGroups_PracticeId",
                schema: "CoreAcademicService",
                table: "PracticeGroups",
                column: "PracticeId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeGroups_SMEId",
                schema: "CoreAcademicService",
                table: "PracticeGroups",
                column: "SMEId");

            migrationBuilder.CreateIndex(
                name: "IX_PracticeOwners_PracticeId",
                schema: "CoreAcademicService",
                table: "PracticeOwners",
                column: "PracticeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PracticeOwners_UserId",
                schema: "CoreAcademicService",
                table: "PracticeOwners",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Practices_Name",
                schema: "CoreAcademicService",
                table: "Practices",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SMEs_PracticeId",
                schema: "CoreAcademicService",
                table: "SMEs",
                column: "PracticeId");

            migrationBuilder.CreateIndex(
                name: "IX_SMEs_UserId",
                schema: "CoreAcademicService",
                table: "SMEs",
                column: "UserId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trainees_PracticeGroupId",
                schema: "CoreAcademicService",
                table: "Trainees",
                column: "PracticeGroupId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PracticeOwners",
                schema: "CoreAcademicService");

            migrationBuilder.DropTable(
                name: "Trainees",
                schema: "CoreAcademicService");

            migrationBuilder.DropTable(
                name: "PracticeGroups",
                schema: "CoreAcademicService");

            migrationBuilder.DropTable(
                name: "Batches",
                schema: "CoreAcademicService");

            migrationBuilder.DropTable(
                name: "SMEs",
                schema: "CoreAcademicService");

            migrationBuilder.DropTable(
                name: "Practices",
                schema: "CoreAcademicService");
        }
    }
}
