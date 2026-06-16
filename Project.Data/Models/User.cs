using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Project.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; } // Уникален номер, идентифициращ потребителя

        [Required]
        [MaxLength(20)]
        public string FirstName { get; set; } // Име (максимум 20 символа)

        [Required]
        [MaxLength(20)]
        public string LastName { get; set; } // Фамилия (максимум 20 символа)

        [Required]
        [Range(18, 81)]
        public int Age { get; set; } // Възраст (в диапазона [18;81])

        [Required]
        [MaxLength(20)]
        public string Username { get; set; } // Потребителско име (максимум 20 символа)

        [Required]
        [MaxLength(70)]
        public string Password { get; set; } // Парола (максимум 70 символа)

        [Required]
        [MaxLength(20)]
        public string Email { get; set; } // Имейл (максимум 20 символа)

        // Списък с рецепти (навигационно свойство)
        public virtual ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();
    }
}