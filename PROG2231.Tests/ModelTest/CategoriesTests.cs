using Xunit;
using PROG2231.Web.Data;
using PROG2231.Web.Models;
using System.Linq;

namespace PROG2231.Tests.ModelTest
{
    public class CategoriesTests
    {
        [Fact]
        public void CanAddAndRetrieveCategory()
        {
            using var db = DbContextFactory.Create();

            var category = new Category
            {
                CategoryName = "Tech",
                Description = "Technology related posts"
            };

            // Act
            db.Categories.Add(category);
            db.SaveChanges();

            var saved = db.Categories.FirstOrDefault(c => c.CategoryName == "Tech");

            // Assert
            Assert.NotNull(saved);
            Assert.True(saved!.CategoryId > 0);
            Assert.Equal("Tech", saved.CategoryName);
            Assert.Equal("Technology related posts", saved.Description);
        }
    }
}
