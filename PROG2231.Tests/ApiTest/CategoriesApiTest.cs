using Xunit;
using PROG2231.Web.Controllers.Api;
using PROG2231.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace PROG2231.Tests.ApiTest
{
    public class CategoriesApiTest
    {
        [Fact]
        public void Get_ReturnsAllCategories()
        {
            // Arrange
            using var db = DbContextFactory.Create();

            var beforeCount = db.Categories.Count();

            db.Categories.Add(new Category { CategoryName = "Tech" });
            db.Categories.Add(new Category { CategoryName = "Art" });
            db.SaveChanges();

            var controller = new CategoriesApiController(db);

            // Act
            var result = controller.Get();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(beforeCount + 2, result.Count());
        }

        [Fact]
        public async Task GetCategory_ReturnsCorrectItem()
        {
            using var db = DbContextFactory.Create();
            var cat = new Category { CategoryName = "Sports" };

            db.Categories.Add(cat);
            db.SaveChanges();

            var controller = new CategoriesApiController(db);

            // Act
            var result = await controller.GetCategory(cat.CategoryId);

            // Assert
            Assert.NotNull(result.Value);
            Assert.Equal("Sports", result.Value.CategoryName);
        }

        [Fact]
        public async Task CreateCategory_AddsNewCategory()
        {
            using var db = DbContextFactory.Create();
            var controller = new CategoriesApiController(db);

            var beforeCount = db.Categories.Count();

            var newCategory = new Category { CategoryName = "Gaming" };

            // Act
            var result = await controller.CreateCategory(newCategory);

            // Assert
            Assert.IsType<CreatedAtActionResult>(result.Result);

            var afterCount = db.Categories.Count();
            Assert.Equal(beforeCount + 1, afterCount);

            var saved = db.Categories.FirstOrDefault(c => c.CategoryName == "Gaming");
            Assert.NotNull(saved);
        }

        [Fact]
        public async Task DeleteCategory_RemovesCategory()
        {
            using var db = DbContextFactory.Create();
            var cat = new Category { CategoryName = "TravelTest" };

            db.Categories.Add(cat);
            db.SaveChanges();

            var controller = new CategoriesApiController(db);

            // Act
            var result = await controller.DeleteCategory(cat.CategoryId);

            // Assert
            Assert.IsType<NoContentResult>(result);

            var deleted = db.Categories.Find(cat.CategoryId);
            Assert.Null(deleted);
        }
    }
}
