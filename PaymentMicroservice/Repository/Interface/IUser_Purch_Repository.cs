using PaymentMicroservice.Models;

namespace PaymentMicroservice.Repository.Interface
{
	public interface IUser_Purch_Repository
	{
		public IEnumerable<User_Purch> GetUserPurchList();

		public IEnumerable<User_Purch> GetPurchByUser(string user);

		public User_Purch AddPurch(User_Purch user_purch);


		//public bool DeletePurch(string user);
	}
}
