using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentMicroservice.Models;
using PaymentMicroservice.Repository.Interface;
using Microsoft.AspNetCore.HttpOverrides;

using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NuGet.Common;
using PaymentMicroservice.Repository;

namespace PaymentMicroservice.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class PaymentController : ControllerBase
	{
		private readonly IConfiguration _config;
		private readonly IUser_Cart_Repository user_cart_repository;
		private readonly IUser_Purch_Repository user_purch_repository;

		public PaymentController(IUser_Cart_Repository _usercartService, IUser_Purch_Repository _userpurchService, IConfiguration config)
		{
			user_cart_repository = _usercartService;
			user_purch_repository = _userpurchService;
			_config = config;
		}

		[HttpGet("[action]")]
		public IEnumerable<User_Cart> GetUserCartList()
		{
			var userList = user_cart_repository.GetUserCartList();
			return userList;
		}


		[HttpGet("[action]/{id}", Name = "GetCartByUser")]
		public IEnumerable<User_Cart> GetCartByUser(string id)
		{
			return user_cart_repository.GetCartByUser(id);
		}


		[HttpPost("[action]")]
		public User_Cart AddCart(User_Cart user_cart)
		{
			return user_cart_repository.AddCart(user_cart);
		}


		[HttpDelete("[action]/{id}")]
		public bool DeleteCartById(int id)
		{
			return user_cart_repository.DeleteCartById(id);
		}


		[HttpDelete("[action]/{id}")]
		public bool DeleteCartByUser(string id)
		{
			return user_cart_repository.DeleteCartByUser(id);
		}



		//====================================================================================



		[HttpGet("[action]")]
		public IEnumerable<User_Purch> GetUserPurchList()
		{
			var userList = user_purch_repository.GetUserPurchList();
			return userList;
		}


		[HttpGet("[action]/{id}", Name = "GetPurchByUser")]
		public IEnumerable<User_Purch> GetPurchByUser(string id)
		{
			return user_purch_repository.GetPurchByUser(id);
		}

		[HttpPost("[action]")]
		public User_Purch AddPurch(User_Purch user_purch)
		{
			return user_purch_repository.AddPurch(user_purch);
		}


	}
}
