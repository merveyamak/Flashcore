using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class LessonToManyToMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Lessons_Exams_ExamId",
                table: "Lessons");

            migrationBuilder.DropIndex(
                name: "IX_Lessons_ExamId",
                table: "Lessons");

            migrationBuilder.DropColumn(
                name: "ExamId",
                table: "Lessons");

            migrationBuilder.CreateTable(
                name: "ExamLessons",
                columns: table => new
                {
                    ExamId = table.Column<int>(type: "int", nullable: false),
                    LessonId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamLessons", x => new { x.ExamId, x.LessonId });
                    table.ForeignKey(
                        name: "FK_ExamLessons_Exams_ExamId",
                        column: x => x.ExamId,
                        principalTable: "Exams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ExamLessons_Lessons_LessonId",
                        column: x => x.LessonId,
                        principalTable: "Lessons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExamLessons_LessonId",
                table: "ExamLessons",
                column: "LessonId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamLessons");

            migrationBuilder.AddColumn<int>(
                name: "ExamId",
                table: "Lessons",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Lessons_ExamId",
                table: "Lessons",
                column: "ExamId");

            migrationBuilder.AddForeignKey(
                name: "FK_Lessons_Exams_ExamId",
                table: "Lessons",
                column: "ExamId",
                principalTable: "Exams",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
