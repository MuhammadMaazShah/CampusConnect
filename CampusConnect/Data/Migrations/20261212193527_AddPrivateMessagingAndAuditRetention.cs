using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CampusConnect.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivateMessagingAndAuditRetention : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemAudits_Items_ItemId",
                table: "ItemAudits");

            migrationBuilder.AlterColumn<int>(
                name: "ItemId",
                table: "ItemAudits",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ItemTitle",
                table: "ItemAudits",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ItemMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    SenderId = table.Column<int>(type: "int", nullable: false),
                    RecipientId = table.Column<int>(type: "int", nullable: false),
                    Body = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    IsRead = table.Column<bool>(type: "bit", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ItemMessages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ItemMessages_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ItemMessages_Users_RecipientId",
                        column: x => x.RecipientId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ItemMessages_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ItemMessages_ItemId_SentAt",
                table: "ItemMessages",
                columns: new[] { "ItemId", "SentAt" });

            migrationBuilder.CreateIndex(
                name: "IX_ItemMessages_RecipientId",
                table: "ItemMessages",
                column: "RecipientId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemMessages_SenderId",
                table: "ItemMessages",
                column: "SenderId");

            migrationBuilder.AddForeignKey(
                name: "FK_ItemAudits_Items_ItemId",
                table: "ItemAudits",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemAudits_Items_ItemId",
                table: "ItemAudits");

            migrationBuilder.DropTable(
                name: "ItemMessages");

            migrationBuilder.DropColumn(
                name: "ItemTitle",
                table: "ItemAudits");

            migrationBuilder.AlterColumn<int>(
                name: "ItemId",
                table: "ItemAudits",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemAudits_Items_ItemId",
                table: "ItemAudits",
                column: "ItemId",
                principalTable: "Items",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
