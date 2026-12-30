using UserMicroservice.DbContexts;
using UserMicroservice.Models;
using UserMicroservice.Repository.Interface;

namespace UserMicroservice.Repository
{
    public class User_Repository : IUser_Repository
    {
        private readonly DbContextClass _dbContext;

        public User_Repository(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }

        public User AddUser(User user)
        {
            var result = _dbContext.Users.Add(user);
            _dbContext.SaveChanges();
            return result.Entity;
        }

        public bool DeleteUser(int id)
        {
            var filteredData = _dbContext.Users.Where(x => x.UserId == id).FirstOrDefault();
            var result = _dbContext.Remove(filteredData);
            _dbContext.SaveChanges();
            return result != null ? true : false;
        }

        public User GetUserById(int id)
        {
            return _dbContext.Users.Where(x => x.UserId == id).FirstOrDefault();
        }


        public User GetUserByTel(string tel)
        {
            User tmp_myuser = new User();

            foreach (User myuser in _dbContext.Users)
            {
                if (myuser.UserTel == tel)
                {
                    tmp_myuser = myuser;
                    break;
                }
            }

            return tmp_myuser;
        }


        public IEnumerable<User> GetUserList()
        {
            return _dbContext.Users.ToList();
        }

        public User UpdateUser(User user)
		{
			//var result = _dbContext.Users.Update(user);
			//_dbContext.SaveChanges();
			// return result.Entity;

			//var oldUser = _dbContext.Users.Find(user.UserTel);
			var oldUser = _dbContext.Users.FirstOrDefault(x => x.UserTel == user.UserTel);
			if (oldUser == null) return null;

			oldUser.UserName = user.UserName;
			oldUser.UserFamily = user.UserFamily;
            oldUser.UserAddress = user.UserAddress;
            oldUser.UserZipCode = user.UserZipCode;


			var result = _dbContext.Users.Update(oldUser);
			_dbContext.SaveChanges();
			return result.Entity;
		}

		public User UpdatePassword(User user)
		{
			var oldUser = _dbContext.Users.FirstOrDefault(x => x.UserTel == user.UserTel);
			if (oldUser == null) return null;

			oldUser.UserPass = user.UserPass;

			var result = _dbContext.Users.Update(oldUser);
			_dbContext.SaveChanges();
			return result.Entity;
		}


	}
}
