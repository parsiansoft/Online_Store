using PaymentMicroservice.DbContexts;
using PaymentMicroservice.Models;
using PaymentMicroservice.Repository.Interface;

namespace PaymentMicroservice.Repository
{
    public class User_Cart_Repository : IUser_Cart_Repository
	{
        private readonly DbContextClass _dbContext;

        public User_Cart_Repository(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }

        public User_Cart AddCart(User_Cart user_cart)
        {
            var result = _dbContext.User_Cart.Add(user_cart);
            _dbContext.SaveChanges();
            return result.Entity;
        }

        public bool DeleteCartById(int id)
        {
            var filteredData = _dbContext.User_Cart.Where(x => x.CartId == id).FirstOrDefault();
            var result = _dbContext.Remove(filteredData);
            _dbContext.SaveChanges();
            return result != null ? true : false;
        }


		public bool DeleteCartByUser(string userTel)
		{
			var filteredData = _dbContext.User_Cart.Where(x => x.UserTel == userTel).FirstOrDefault();
			var result = _dbContext.Remove(filteredData);
			_dbContext.SaveChanges();
			return result != null ? true : false;
		}

		public IEnumerable<User_Cart> GetCartByUser(string userTel)
        {
            List<User_Cart> mm = new List<User_Cart>();

			foreach (User_Cart myuser in _dbContext.User_Cart)
            {
                if (myuser.UserTel == userTel)
                {
					mm.Add(myuser);
				}
            }

            return mm;
        }


        public IEnumerable<User_Cart> GetUserCartList()
		{
            return _dbContext.User_Cart.ToList();
        }


	}
}
