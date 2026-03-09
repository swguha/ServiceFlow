using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceFlow.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProvider : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_ServiceProviders_ServiceProviderId",
                table: "BookingItems");

            migrationBuilder.DropColumn(
                name: "ProviderId",
                table: "BookingItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "ServiceProviderId",
                table: "BookingItems",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_ServiceProviders_ServiceProviderId",
                table: "BookingItems",
                column: "ServiceProviderId",
                principalTable: "ServiceProviders",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BookingItems_ServiceProviders_ServiceProviderId",
                table: "BookingItems");

            migrationBuilder.AlterColumn<Guid>(
                name: "ServiceProviderId",
                table: "BookingItems",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ProviderId",
                table: "BookingItems",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_BookingItems_ServiceProviders_ServiceProviderId",
                table: "BookingItems",
                column: "ServiceProviderId",
                principalTable: "ServiceProviders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
