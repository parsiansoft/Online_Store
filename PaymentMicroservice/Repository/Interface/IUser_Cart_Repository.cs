using PaymentMicroservice.Models;

namespace PaymentMicroservice.Repository.Interface
{
	public interface IUser_Cart_Repository
	{
		public IEnumerable<User_Cart> GetUserCartList();

		public IEnumerable<User_Cart> GetCartByUser(string userTel);

		public User_Cart AddCart(User_Cart user_cart);

		public bool DeleteCartById(int id);

		public bool DeleteCartByUser(string userTel);

	}
}
