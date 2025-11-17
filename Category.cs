using System.ComponentModel.DataAnnotations;

namespace WebApplication5.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        public string CategoryName { get; set; }

        public string SubcategoryName { get; set; }

        public string Description { get; set; }
    }
}