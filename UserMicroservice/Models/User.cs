using System.ComponentModel.DataAnnotations;

namespace UserMicroservice.Models
{
    public class User
    {
		[Key]
		public int UserId { get; set; }
        public string? UserName { get; set; }
		public string? UserFamily { get; set; }
		public string? UserTel { get; set; }
		public string? UserAddress { get; set; }
		public string? UserZipCode { get; set; }
		public string? UserPass { get; set; }
        public string? UserRole { get; set; }
    }
}
