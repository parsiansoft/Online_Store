using System.ComponentModel.DataAnnotations;

namespace ViewProject.Models
{
    public class Product
    {
		[Key]
		public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? ProductDescription { get; set; }
        public string? ProductCategory { get; set; }
        public int ProductPrice { get; set; }
        public int ProductStock { get; set; }
		public string? ProductUser { get; set; }
	}
}
