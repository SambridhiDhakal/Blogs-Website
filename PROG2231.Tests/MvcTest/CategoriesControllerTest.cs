using Xunit;
using PROG2231.Web.Controllers;
using PROG2231.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PROG2231.Tests.MvcTest
{
    public class CategoriesControllerTest
    {
        [Fact]
        public async Task Index_ReturnsView_WithCategories()
        {
            // Arrange
            using var db = DbContextFactory.Create();

            var beforeCount = db.Categories.Count();

            db.Categories.Add(new Category { CategoryName = "Tech" });
            db.Categories.Add(new Category { CategoryName = "News" });
            db.SaveChanges();

            var controller = new CategoriesController(db);

            // Act
            var result = await controller.Index() as ViewResult;
            var model = result?.Model as IEnumerable<Category>;

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(model);
            Assert.Equal(beforeCount + 2, model!.Count());
        }
    }
}
