using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjectBook.Migrations
{
    /// <inheritdoc />
    public partial class ProjectMigrationsTwo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_userId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_userId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "userId",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "ReleaseTime",
                table: "Books",
                newName: "CreatedAt");

            migrationBuilder.AddColumn<int>(
                name: "AuthorId",
                table: "Books",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_AuthorId",
                table: "Books",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Books_Users_AuthorId",
                table: "Books");

            migrationBuilder.DropIndex(
                name: "IX_Books_AuthorId",
                table: "Books");

            migrationBuilder.DropColumn(
                name: "AuthorId",
                table: "Books");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "Books",
                newName: "ReleaseTime");

            migrationBuilder.AddColumn<int>(
                name: "userId",
                table: "Books",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Books_userId",
                table: "Books",
                column: "userId");

            migrationBuilder.AddForeignKey(
                name: "FK_Books_Users_userId",
                table: "Books",
                column: "userId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
