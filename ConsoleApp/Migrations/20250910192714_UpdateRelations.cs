using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Inst_Instructor_InstructorId",
                table: "Course_Inst");

            migrationBuilder.DropIndex(
                name: "IX_Course_Inst_InstructorId",
                table: "Course_Inst");

            migrationBuilder.DropColumn(
                name: "CourseInstId",
                table: "Course_Inst");

            migrationBuilder.DropColumn(
                name: "InstructorId",
                table: "Course_Inst");

            migrationBuilder.AlterColumn<string>(
                name: "evaluate",
                table: "Course_Inst",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Inst_Instructor_inst_ID",
                table: "Course_Inst",
                column: "inst_ID",
                principalTable: "Instructor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Course_Inst_Instructor_inst_ID",
                table: "Course_Inst");

            migrationBuilder.AlterColumn<string>(
                name: "evaluate",
                table: "Course_Inst",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CourseInstId",
                table: "Course_Inst",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "InstructorId",
                table: "Course_Inst",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Course_Inst_InstructorId",
                table: "Course_Inst",
                column: "InstructorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Course_Inst_Instructor_InstructorId",
                table: "Course_Inst",
                column: "InstructorId",
                principalTable: "Instructor",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
