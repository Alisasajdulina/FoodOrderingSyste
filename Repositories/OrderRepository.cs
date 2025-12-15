using FoodOrderingSystem.Data;
using FoodOrderingSystem.Interfaces;
using FoodOrderingSystem.Models;

namespace FoodOrderingSystem.Repositories
{
    public class OrderRepository : Repository<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

