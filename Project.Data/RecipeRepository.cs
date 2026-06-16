using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Project.Data.Models;

namespace Project.Data.Services
{
    public class RecipeRepository
    {
        private readonly AppDbContext _context;

        public RecipeRepository(AppDbContext context)
        {
            _context = context;
        }

        // CREATE: Добавяне
        public void Add(Recipe recipe)
        {
            _context.Recipes.Add(recipe);
            _context.SaveChanges();
        }

        // READ: Всички рецепти (Точно този метод ни трябва за теста на ред 51!)
        public List<Recipe> GetAll()
        {
            return _context.Recipes.Include(r => r.Category).Include(r => r.User).ToList();
        }

        // READ: По ID
        public Recipe GetById(int id)
        {
            return _context.Recipes.Find(id);
        }

        // UPDATE: Редакция
        public void Update(Recipe recipe)
        {
            _context.Recipes.Update(recipe);
            _context.SaveChanges();
        }

        // DELETE: Изтриване
        public void Delete(int id)
        {
            var recipe = _context.Recipes.Find(id);
            if (recipe != null)
            {
                _context.Recipes.Remove(recipe);
                _context.SaveChanges();
            }
        }
    }
}