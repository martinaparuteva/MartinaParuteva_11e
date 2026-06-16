using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Project.Data;
using Project.Data.Models;
using Project.Data.Services;
using System;
using System.Linq;

namespace Project.Tests
{
    [TestClass]
    public class CategoryTests
    {
        private DbContextOptions<AppDbContext> GetOptions()
        {
            return new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [TestMethod]
        public void Test_AddCategory_ShouldSaveCorrectly()
        {
            var options = GetOptions();

            using (var context = new TestDbContext(options))
            {
                var repo = new CategoryRepository(context);
                var category = new Category { Name = "Десерти" };

                repo.Add(category);
            }

            using (var context = new TestDbContext(options))
            {
                var repo = new CategoryRepository(context);
                var allCategories = repo.GetAll();

                Assert.AreEqual(1, allCategories.Count);
                Assert.AreEqual("Десерти", allCategories.First().Name);
            }
        }

        [TestMethod]
        public void Test_DeleteCategory_ShouldRemoveCorrectly()
        {
            var options = GetOptions();
            int categoryId;

            using (var context = new TestDbContext(options))
            {
                var repo = new CategoryRepository(context);
                var category = new Category { Name = "Супи" };
                repo.Add(category);
                categoryId = category.Id;
            }

            using (var context = new TestDbContext(options))
            {
                var repo = new CategoryRepository(context);
                repo.Delete(categoryId);
            }

            using (var context = new TestDbContext(options))
            {
                var repo = new CategoryRepository(context);
                var allCategories = repo.GetAll();

                Assert.AreEqual(0, allCategories.Count);
            }
        }
    }
}