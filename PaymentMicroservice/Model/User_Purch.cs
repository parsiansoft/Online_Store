using System.ComponentModel.DataAnnotations;

namespace PaymentMicroservice.Models
{
	public class User_Purch
	{
		[Key]
		public int PurchId { get; set; }
		public string? UserTel { get; set; }
		public int? ProductId { get; set; }
		public string? ProductName { get; set; }
		public string? ProductCategory { get; set; }
		public int? ProductPrice { get; set; }
		public string? PurchDate { get; set; }
		public string? PurchTime { get; set; }

	}
}
