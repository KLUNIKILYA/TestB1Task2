using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class addBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AccountId1",
                table: "BalanceEntries",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_BalanceEntries_AccountId1",
                table: "BalanceEntries",
                column: "AccountId1");

            migrationBuilder.AddForeignKey(
                name: "FK_BalanceEntries_Accounts_AccountId1",
                table: "BalanceEntries",
                column: "AccountId1",
                principalTable: "Accounts",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BalanceEntries_Accounts_AccountId1",
                table: "BalanceEntries");

            migrationBuilder.DropIndex(
                name: "IX_BalanceEntries_AccountId1",
                table: "BalanceEntries");

            migrationBuilder.DropColumn(
                name: "AccountId1",
                table: "BalanceEntries");
        }
    }
}
