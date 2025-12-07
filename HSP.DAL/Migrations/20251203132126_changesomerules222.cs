using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HSP.DAL.Migrations
{
    /// <inheritdoc />
    public partial class changesomerules222 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_AspNetUsers_CustomerId1",
                table: "Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_Requests_AspNetUsers_ServiceProviderId1",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_CustomerId1",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_ServiceProviderId1",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "CustomerId1",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "ServiceProviderId1",
                table: "Requests");

            migrationBuilder.AlterColumn<string>(
                name: "ServiceProviderId",
                table: "Requests",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<string>(
                name: "CustomerId",
                table: "Requests",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_CustomerId",
                table: "Requests",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_ServiceProviderId",
                table: "Requests",
                column: "ServiceProviderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_AspNetUsers_CustomerId",
                table: "Requests",
                column: "CustomerId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_AspNetUsers_ServiceProviderId",
                table: "Requests",
                column: "ServiceProviderId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.NoAction);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Requests_AspNetUsers_CustomerId",
                table: "Requests");

            migrationBuilder.DropForeignKey(
                name: "FK_Requests_AspNetUsers_ServiceProviderId",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_CustomerId",
                table: "Requests");

            migrationBuilder.DropIndex(
                name: "IX_Requests_ServiceProviderId",
                table: "Requests");

            migrationBuilder.AlterColumn<Guid>(
                name: "ServiceProviderId",
                table: "Requests",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<Guid>(
                name: "CustomerId",
                table: "Requests",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AddColumn<string>(
                name: "CustomerId1",
                table: "Requests",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ServiceProviderId1",
                table: "Requests",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Requests_CustomerId1",
                table: "Requests",
                column: "CustomerId1");

            migrationBuilder.CreateIndex(
                name: "IX_Requests_ServiceProviderId1",
                table: "Requests",
                column: "ServiceProviderId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_AspNetUsers_CustomerId1",
                table: "Requests",
                column: "CustomerId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Requests_AspNetUsers_ServiceProviderId1",
                table: "Requests",
                column: "ServiceProviderId1",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }
    }
}
