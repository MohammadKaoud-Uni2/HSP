using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSP.DAL.Migrations
{
    /// <inheritdoc />
    public partial class ChangeSomeRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "Requests");
        }
    }
}
