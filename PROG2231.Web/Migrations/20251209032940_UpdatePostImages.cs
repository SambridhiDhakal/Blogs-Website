using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROG2231.Web.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePostImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "PostImages",
                keyColumn: "PostImageId",
                keyValue: 1,
                column: "ImageAddress",
                value: "https://images.pexels.com/photos/457882/pexels-photo-457882.jpeg");

            migrationBuilder.InsertData(
                table: "PostImages",
                columns: new[] { "PostImageId", "ImageAddress", "PostId" },
                values: new object[] { 3, "https://images.pexels.com/photos/3855951/pexels-photo-3855951.jpeg", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PostImages",
                keyColumn: "PostImageId",
                keyValue: 3);

            migrationBuilder.UpdateData(
                table: "PostImages",
                keyColumn: "PostImageId",
                keyValue: 1,
                column: "ImageAddress",
                value: "https://picsum.photos/650/400?image=1050");
        }
    }
}
