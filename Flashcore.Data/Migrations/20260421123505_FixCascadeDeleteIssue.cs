using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class FixCascadeDeleteIssue : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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
        }
    }
}
