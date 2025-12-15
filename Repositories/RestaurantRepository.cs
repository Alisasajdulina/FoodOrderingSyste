using FoodOrderingSystem.Data;
using FoodOrderingSystem.Interfaces;
using FoodOrderingSystem.Models;

namespace FoodOrderingSystem.Repositories
{
    public class RestaurantRepository : Repository<Restaurant>, IRestaurantRepository
    {
        public RestaurantRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

