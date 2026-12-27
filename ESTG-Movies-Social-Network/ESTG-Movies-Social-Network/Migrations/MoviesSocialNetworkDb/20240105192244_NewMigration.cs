using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ESTG_Movies_Social_Network.Migrations.MoviesSocialNetworkDb
{
    /// <inheritdoc />
    public partial class NewMigration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Discussion",
                columns: table => new
                {
                    DiscussionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TMDbMovieID = table.Column<int>(type: "int", nullable: false),
                    DiscussionText = table.Column<string>(type: "text", nullable: true),
                    UserIDFk = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Discussi__7E8E39C0564DD676", x => x.DiscussionId);
                });

            migrationBuilder.CreateTable(
                name: "List",
                columns: table => new
                {
                    ListID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ListName = table.Column<string>(type: "varchar(25)", unicode: false, maxLength: 25, nullable: true),
                    UserIDFk = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__List__E3832865DCF57018", x => x.ListID);
                });

            migrationBuilder.CreateTable(
                name: "Ratings",
                columns: table => new
                {
                    RatingID = table.Column<int>(type: "int", nullable: false),
                    UserIDFk = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TMDbMovieIDFk = table.Column<int>(type: "int", nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Ratings__FCCDF85CA553DE9A", x => x.RatingID);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    CommentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FkCommentID = table.Column<int>(type: "int", nullable: true),
                    FkIdDiscussion = table.Column<int>(type: "int", nullable: true),
                    UserIDFk = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    TMDbMovieID = table.Column<int>(type: "int", nullable: true),
                    CommentText = table.Column<string>(type: "text", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__Comments__C3B4DFAAB849F575", x => x.CommentID);
                    table.ForeignKey(
                        name: "FK__Comments__FkComm__4222D4EF",
                        column: x => x.FkCommentID,
                        principalTable: "Comments",
                        principalColumn: "CommentID");
                    table.ForeignKey(
                        name: "FK__Comments__FkIdDi__4316F928",
                        column: x => x.FkIdDiscussion,
                        principalTable: "Discussion",
                        principalColumn: "DiscussionId");
                });

            migrationBuilder.CreateTable(
                name: "MoviesList",
                columns: table => new
                {
                    MovieListID = table.Column<int>(type: "int", nullable: false),
                    TMDbMovieID = table.Column<int>(type: "int", nullable: true),
                    ListIdFk = table.Column<int>(type: "int", nullable: true),
                    UserIDFk = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__MoviesLi__EC4E07ACE10F8009", x => x.MovieListID);
                    table.ForeignKey(
                        name: "FK__MoviesLis__ListI__3C69FB99",
                        column: x => x.ListIdFk,
                        principalTable: "List",
                        principalColumn: "ListID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_FkCommentID",
                table: "Comments",
                column: "FkCommentID");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_FkIdDiscussion",
                table: "Comments",
                column: "FkIdDiscussion");

            migrationBuilder.CreateIndex(
                name: "IX_MoviesList_ListIdFk",
                table: "MoviesList",
                column: "ListIdFk");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "MoviesList");

            migrationBuilder.DropTable(
                name: "Ratings");

            migrationBuilder.DropTable(
                name: "Discussion");

            migrationBuilder.DropTable(
                name: "List");
        }
    }
}
