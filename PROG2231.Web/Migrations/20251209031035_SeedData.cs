using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PROG2231.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Food", null },
                    { 2, "Travel", null },
                    { 3, "Lifestyle", null }
                });

            migrationBuilder.InsertData(
                table: "Tags",
                columns: new[] { "TagId", "TagName" },
                values: new object[,]
                {
                    { 1, "vacation" },
                    { 2, "mountains" },
                    { 3, "computer" }
                });

            migrationBuilder.InsertData(
                table: "Posts",
                columns: new[] { "PostId", "BlogAuthor", "CategoryId", "CreatedAt", "PostContent", "PostTitle" },
                values: new object[,]
                {
                    { 1, "Admin", 3, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Artificial intelligence continues to grow rapidly...", "The Future of AI in 2025" },
                    { 2, "Admin", 2, new DateTime(2024, 1, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Travel is back! Here are the best cities...", "Top 5 Cities to Visit This Summer" }
                });

            migrationBuilder.InsertData(
                table: "PostImages",
                columns: new[] { "PostImageId", "ImageAddress", "PostId" },
                values: new object[,]
                {
                    { 1, "https://picsum.photos/650/400?image=1050", 1 },
                    { 2, "https://picsum.photos/650/400?image=1041", 2 }
                });

            migrationBuilder.InsertData(
                table: "PostTag",
                columns: new[] { "PostsPostId", "TagsTagId" },
                values: new object[,]
                {
                    { 1, 3 },
                    { 2, 1 },
                    { 2, 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PostImages",
                keyColumn: "PostImageId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "PostImages",
                keyColumn: "PostImageId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostsPostId", "TagsTagId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostsPostId", "TagsTagId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "PostTag",
                keyColumns: new[] { "PostsPostId", "TagsTagId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "TagId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "TagId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Tags",
                keyColumn: "TagId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);
        }
    }
}
