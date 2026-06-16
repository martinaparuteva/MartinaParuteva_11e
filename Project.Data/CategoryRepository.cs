using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Project.Data.Models;

namespace Project.Data.Services
{
    public class CategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        // CREATE: Добавяне
        public void Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        // READ: Всички категории
        public List<Category> GetAll()
        {
            return _context.Categories.Include(c => c.Recipes).ToList();
        }

        // READ: По ID
        public Category GetById(int id)
        {
            return _context.Categories.Find(id);
        }

        // UPDATE: Редакция
        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        // DELETE: Изтриване
        public void Delete(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }
    }
}