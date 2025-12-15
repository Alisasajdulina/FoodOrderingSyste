using FoodOrderingSystem.Data;
using FoodOrderingSystem.Interfaces;
using FoodOrderingSystem.Models;

namespace FoodOrderingSystem.Repositories
{
    public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

