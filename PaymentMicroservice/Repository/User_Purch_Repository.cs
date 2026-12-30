using PaymentMicroservice.DbContexts;
using PaymentMicroservice.Models;
using PaymentMicroservice.Repository.Interface;

namespace PaymentMicroservice.Repository
{
    public class User_Purch_Repository : IUser_Purch_Repository
	{
        private readonly DbContextClass _dbContext;

        public User_Purch_Repository(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }

        public User_Purch AddPurch(User_Purch user_purch)
        {
            var result = _dbContext.User_Purch.Add(user_purch);
            _dbContext.SaveChanges();
            return result.Entity;
        }


		//public bool DeleteCartByUser(string userTel)
		//{
		//	var filteredData = _dbContext.User_Cart.Where(x => x.UserTel == userTel).FirstOrDefault();
		//	var result = _dbContext.Remove(filteredData);
		//	_dbContext.SaveChanges();
		//	return result != null ? true : false;
		//}


		public IEnumerable<User_Purch> GetPurchByUser(string userTel)
        {
			List<User_Purch> mm = new List<User_Purch>();

			foreach (User_Purch myuser in _dbContext.User_Purch)
			{
				if (myuser.UserTel == userTel)
				{
					mm.Add(myuser);
				}
			}

			return mm;
		}


        public IEnumerable<User_Purch> GetUserPurchList()
		{
            return _dbContext.User_Purch.ToList();
        }


	}
}
