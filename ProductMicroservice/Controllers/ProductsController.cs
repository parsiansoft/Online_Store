using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductMicroservice.Models;
using ProductMicroservice.Repository.Interface;
using Microsoft.AspNetCore.HttpOverrides;

using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProductMicroservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProduct_Repository product_repository;
        public ProductsController(IProduct_Repository _product_repository)
        {
            product_repository = _product_repository;
        }
        [HttpGet("[action]")]
        public IEnumerable<Product> ProductList()
        {
            var productList = product_repository.GetProductList();
            return productList;
        }


        [HttpGet("[action]/{id}")]
        public IEnumerable<Product> SearchProductByName(string id)
        {
            var productList = product_repository.SearchProductByName(id);
            return productList;
        }


        [HttpGet("[action]/{id}")]
		public IEnumerable<Product> GetProductByCategory(string id)
		{
			var productList = product_repository.GetProductByCategory(id);
			return productList;
		}


		[HttpGet("[action]/{id}", Name = "GetProductById")]
		// GET: api/Product/GetProductById/3
		public Product GetProductById(int id)
        {
            return product_repository.GetProductById(id);
        }


		// GET: api/Product/GetProductByName/5/Asus
		[HttpGet("[action]/{id}/{id2}", Name = "GetProductByName")]
        public IActionResult GetProductByName(int id, string id2)
        {
            //string remoteIpAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString() == "::1" ? "127.0.0.1" : Request.HttpContext.Connection.RemoteIpAddress.ToString();
            if (id == 1)
            {
                var product = product_repository.GetProductByName(id2);
                return new OkObjectResult(product);
            }

			else if (id == 2)
			{
				var product = product_repository.GetProductByUser(id2);
				return new OkObjectResult(product);
			}
            else
            {
				return new OkObjectResult("");
			}
		}


		[HttpPut("[action]/{id}", Name = "Sell_Product")]
		public bool Sell_Product(int id)
		{
			return product_repository.Sell_Product(id);
		}

		[HttpPost("[action]")]
        public Product AddProduct(Product product)
        {
            return product_repository.AddProduct(product);
        }
        [HttpPut("[action]")]
        public Product UpdateProduct(Product product)
        {
            return product_repository.UpdateProduct(product);
        }
        [HttpDelete("[action]/{id}")]
        public bool DeleteProduct(int id)
        {
            return product_repository.DeleteProduct(id);
        }

    }
}
