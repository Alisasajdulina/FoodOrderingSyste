using FoodOrderingSystem.Data;
using FoodOrderingSystem.Interfaces;
using FoodOrderingSystem.Models;

namespace FoodOrderingSystem.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}

