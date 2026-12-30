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
using ProductMicroservice.Repository;

namespace ProductMicroservice.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class CategoriesController : ControllerBase
	{
		private readonly ICategory_Repository category_repository;
		public CategoriesController(ICategory_Repository _category_repository)
		{
			category_repository = _category_repository;
		}
		[HttpGet("[action]")]
		public IEnumerable<Category> CategoryList()
		{
			var categoryList = category_repository.GetCategoryList();
			return categoryList;

		}
		//GET: 	api/Categories/5
		[HttpGet("[action]/{id}", Name = "GetCategoryById")]
		public Category GetCategoryById(int id)
		{
			return category_repository.GetCategoryById(id);
		}

		// GET: api/Category/ByName/Asus
		[HttpGet("[action]/{id}", Name = "GetCategoryByName")]
		public Category GetUserByName(string id)
		{
			return  category_repository.GetCategoryByName(id);
		}


		[HttpPost("[action]")]
		public Category AddCategory(Category category)
		{
			return category_repository.AddCategory(category);
		}
		[HttpPut("[action]")]
		public Category UpdateCategory(Category category)
		{
			return category_repository.UpdateCategory(category);
		}
		[HttpDelete("[action]/{id}")]
		public bool DeleteCategory(int id)
		{
			return category_repository.DeleteCategory(id);
		}
	}
}
