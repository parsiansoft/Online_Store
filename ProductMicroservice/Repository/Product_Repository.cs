using ProductMicroservice.DbContexts;
using ProductMicroservice.Models;
using ProductMicroservice.Repository.Interface;
using System.Collections;
using System.Collections.Generic;

namespace ProductMicroservice.Repository
{
    public class Product_Repository : IProduct_Repository
	{
        private readonly DbContextClass _dbContext;

        public Product_Repository(DbContextClass dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Product> GetProductList()
        {
            return _dbContext.Products.ToList();
        }
        public Product GetProductById(int id)
        {
            return _dbContext.Products.Where(x => x.ProductId == id).FirstOrDefault();
        }

        public Product GetProductByName(string product)
        {
            Product tmp_mypro = new Product();

            foreach (Product mypro in _dbContext.Products)
            {
                if (mypro.ProductName.ToLower() == product.ToLower())
                {
                    tmp_mypro = mypro;
                    break;
                }
            }

            return tmp_mypro;
        }


        public List<Product> SearchProductByName(string product)
        {
            List<Product> mm = new List<Product>(); ;

            foreach (Product mypro in _dbContext.Products)
            {
                if (mypro.ProductName.ToLower().Contains(product.ToLower()) == true)
                {
                    mm.Add(mypro);
                    break;
                }
            }

            return mm;
        }


        public List<Product> GetProductByCategory(string category)
		{
			List<Product> mm = new List<Product>(); ;

			foreach (Product mypro in _dbContext.Products)
			{
				if (mypro.ProductCategory.ToLower() == category.ToLower())
				{
					mm.Add(mypro);
				}
			}

			return mm;
		}


		public List<Product> GetProductByUser(string user)
		{
            List<Product> mm = new List<Product>(); ;

			foreach (Product mypro in _dbContext.Products)
			{
                if (mypro.ProductUser == user)
				{
                    mm.Add(mypro);
				}
			}

			return mm;
		}


		public bool Sell_Product(int id)
		{
			var oldProduct = _dbContext.Products.FirstOrDefault(x => x.ProductId == id);
			if (oldProduct == null) return false;

            if(oldProduct.ProductStock <1) return false;

            oldProduct.ProductStock -= 1;

			var result = _dbContext.Products.Update(oldProduct);
			_dbContext.SaveChanges();

			return true;
		}


		public Product AddProduct(Product product)
        {
            var result = _dbContext.Products.Add(product);
            _dbContext.SaveChanges();
            return result.Entity;
        }

        public Product UpdateProduct(Product product)
        {
            var result = _dbContext.Products.Update(product);
            _dbContext.SaveChanges();
            return result.Entity;
        }
        public bool DeleteProduct(int id)
        {
            var filteredData = _dbContext.Products.Where(x => x.ProductId == id).FirstOrDefault();
            var result = _dbContext.Remove(filteredData);
            _dbContext.SaveChanges();
            return result != null ? true : false;
        }
    }
}
