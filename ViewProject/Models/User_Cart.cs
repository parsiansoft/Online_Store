using System.ComponentModel.DataAnnotations;

namespace ViewProject.Models
{
	public class User_Cart
	{
		[Key]
		public int CartId { get; set; }
		public string? UserTel { get; set; }
		public string? ProductId { get; set; }

	}
}
