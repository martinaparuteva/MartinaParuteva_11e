using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project.Data.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; } // Уникален номер, идентифициращ категорията

        [Required] // Единствено названието е задължително поле
        [MaxLength(20)]
        public string Name { get; set; } // Название на категорията (максимум 20 символа)

        // Списък с рецепти към категорията
        public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}