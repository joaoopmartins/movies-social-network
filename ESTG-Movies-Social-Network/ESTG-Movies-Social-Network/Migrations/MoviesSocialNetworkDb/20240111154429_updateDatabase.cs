using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESTG_Movies_Social_Network.Migrations.MoviesSocialNetworkDb
{
    /// <inheritdoc />
    public partial class updateDatabase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiscussionIdFk",
                table: "Discussion",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "numero",
                table: "Discussion",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiscussionIdFk",
                table: "Discussion");

            migrationBuilder.DropColumn(
                name: "numero",
                table: "Discussion");
        }
    }
}
