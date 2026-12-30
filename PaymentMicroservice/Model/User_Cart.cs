using System.ComponentModel.DataAnnotations;

namespace PaymentMicroservice.Models
{
	public class User_Cart
	{
		[Key]
		public int CartId { get; set; }
		public string? UserTel { get; set; }
		public int? ProductId { get; set; }

	}
}
