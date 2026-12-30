using UserMicroservice.Models;

namespace UserMicroservice.Repository.Interface
{
    public interface IUser_Repository
    {
        public IEnumerable<User> GetUserList();

        public User GetUserById(int id);

        public User GetUserByTel(string user);

        public User AddUser(User user);

        public User UpdateUser(User user);

		public User UpdatePassword(User user);

		public bool DeleteUser(int id);
    }
}
