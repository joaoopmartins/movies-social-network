using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESTG_Movies_Social_Network.Migrations.MoviesSocialNetworkDb
{
    /// <inheritdoc />
    public partial class UpdateDiscussion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK__Comments__FkIdDi__4316F928",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "numero",
                table: "Discussion");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "Discussion",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Discussion_DiscussionIdFk",
                table: "Discussion",
                column: "DiscussionIdFk");

            migrationBuilder.AddForeignKey(
                name: "FK_Discussion_Discussion",
                table: "Discussion",
                column: "DiscussionIdFk",
                principalTable: "Discussion",
                principalColumn: "DiscussionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Discussion_Discussion",
                table: "Discussion");

            migrationBuilder.DropIndex(
                name: "IX_Discussion_DiscussionIdFk",
                table: "Discussion");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "Discussion");

            migrationBuilder.AddColumn<int>(
                name: "numero",
                table: "Discussion",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK__Comments__FkIdDi__4316F928",
                table: "Comments",
                column: "FkIdDiscussion",
                principalTable: "Discussion",
                principalColumn: "DiscussionId");
        }
    }
}
