using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ATSM.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatedTimesheetLogic : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ProjectName",
                table: "Timesheets",
                newName: "TaskName");

            migrationBuilder.RenameColumn(
                name: "HoursWorked",
                table: "Timesheets",
                newName: "Duration");

            migrationBuilder.AlterColumn<int>(
                name: "IsApproved",
                table: "Timesheets",
                type: "int",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Timesheets",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Timesheets");

            migrationBuilder.RenameColumn(
                name: "TaskName",
                table: "Timesheets",
                newName: "ProjectName");

            migrationBuilder.RenameColumn(
                name: "Duration",
                table: "Timesheets",
                newName: "HoursWorked");

            migrationBuilder.AlterColumn<bool>(
                name: "IsApproved",
                table: "Timesheets",
                type: "bit",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }
    }
}
