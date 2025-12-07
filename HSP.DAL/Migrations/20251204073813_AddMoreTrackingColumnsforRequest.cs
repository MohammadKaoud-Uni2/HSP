using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSP.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreTrackingColumnsforRequest : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChanged",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsRead",
                table: "Requests",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReservationUpdatedAt",
                table: "Requests",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChanged",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "IsRead",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "ReservationUpdatedAt",
                table: "Requests");
        }
    }
}
