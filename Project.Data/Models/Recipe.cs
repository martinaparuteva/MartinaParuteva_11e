using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.Data.Models
{
    public class Recipe
    {
        [Key]
        public int Id { get; set; } // Уникален номер, идентифициращ рецептата

        [Required] // Единствено названието да бъде задължително поле
        [MaxLength(20)]
        public string Name { get; set; } // Название на рецептата (максимум 20 символа)

        [MaxLength(500)]
        public string Description { get; set; } // Описание (максимум 500 символа)

        [MaxLength(100)]
        public string Comments { get; set; } // Коментари (максимум 100 символа)

        // Връзка към Категория
        public int? CategoryId { get; set; }
        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }

        // Връзка към Потребител
        public int UserId { get; set; }
        [ForeignKey(nameof(UserId))]
        public virtual User User { get; set; }
    }
}