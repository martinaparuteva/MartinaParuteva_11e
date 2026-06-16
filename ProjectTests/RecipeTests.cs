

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
    public class RecipeTests
    {
        private DbContextOptions<AppDbContext> GetOptions()
        {
            // Всеки път създава уникално име на базата, за да не се бъркат тестовете помежду си
            return new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }

        [TestMethod]
        public void Test_AddRecipe_ShouldSaveCorrectly()
        {
            var options = GetOptions();

            // 1. Подготовка на данни
            using (var context = new TestDbContext(options))
            {
                var user = new User
                {
                    FirstName = "Иван",
                    LastName = "Иванов",
                    Age = 20,
                    Username = "ivan" + Guid.NewGuid().ToString().Substring(0, 5), // Уникално потребителско име
                    Password = "123",
                    Email = "ivan@mail.bg"
                };
                context.Users.Add(user);
                context.SaveChanges();

                var repo = new RecipeRepository(context);
                var recipe = new Recipe { Name = "Мусака", UserId = user.Id };

                // 2. Изпълнение на метода
                repo.Add(recipe);
            }

            // 3. Проверка в нов чист контекст
            using (var context = new TestDbContext(options))
            {
                var repo = new RecipeRepository(context);
                var allRecipes = repo.GetAll();

                Assert.AreEqual(1, allRecipes.Count);
                Assert.AreEqual("Мусака", allRecipes.First().Name);
            }
        }
    }

    // Помощният тестов контекст
    public class TestDbContext : AppDbContext
    {
        public TestDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }
    }
}