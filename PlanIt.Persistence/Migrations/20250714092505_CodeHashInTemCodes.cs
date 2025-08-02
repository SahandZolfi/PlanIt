using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlanIt.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CodeHashInTemCodes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Code",
                table: "UserTempCodes",
                newName: "CodeHash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CodeHash",
                table: "UserTempCodes",
                newName: "Code");
        }
    }
}
