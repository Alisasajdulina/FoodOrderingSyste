using System.ComponentModel.DataAnnotations;

namespace FoodOrderingSystem.Models
{
    public class Restaurant
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Address { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public ICollection<Dish> Dishes { get; set; }
        public ICollection<Order> Orders { get; set; }
    }
}

