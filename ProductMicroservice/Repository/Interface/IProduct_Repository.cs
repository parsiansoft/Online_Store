using ProductMicroservice.Models;

namespace ProductMicroservice.Repository.Interface
{
    public interface IProduct_Repository
	{
        public IEnumerable<Product> GetProductList();

        public List<Product> SearchProductByName(string category);

        public List<Product> GetProductByCategory(string category);

		public Product GetProductById(int id);

        public Product GetProductByName(string product);

		public List<Product> GetProductByUser(string product);

        public bool Sell_Product(int id);

		public Product AddProduct(Product product);

        public Product UpdateProduct(Product product);

        public bool DeleteProduct(int id);

    }
}
