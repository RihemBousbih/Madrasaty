using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MadrasatyBackend.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixMembersModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recitations_Members_MemberId",
                table: "Recitations");

            migrationBuilder.RenameColumn(
                name: "MemberId",
                table: "Recitations",
                newName: "StudentId");

            migrationBuilder.RenameIndex(
                name: "IX_Recitations_MemberId",
                table: "Recitations",
                newName: "IX_Recitations_StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recitations_Members_StudentId",
                table: "Recitations",
                column: "StudentId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Recitations_Members_StudentId",
                table: "Recitations");

            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "Recitations",
                newName: "MemberId");

            migrationBuilder.RenameIndex(
                name: "IX_Recitations_StudentId",
                table: "Recitations",
                newName: "IX_Recitations_MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Recitations_Members_MemberId",
                table: "Recitations",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
