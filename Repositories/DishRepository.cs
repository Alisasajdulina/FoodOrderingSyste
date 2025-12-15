using FoodOrderingSystem.Data;
using FoodOrderingSystem.Interfaces;
using FoodOrderingSystem.Models;

namespace FoodOrderingSystem.Repositories
{
    public class DishRepository : Repository<Dish>, IDishRepository
    {
        public DishRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

