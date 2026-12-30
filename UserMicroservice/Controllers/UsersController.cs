using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserMicroservice.Models;
using UserMicroservice.Repository.Interface;
using Microsoft.AspNetCore.HttpOverrides;

using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using NuGet.Common;


namespace UserMicroservice.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly IUser_Repository user_repository;
        public UsersController(IUser_Repository _userService, IConfiguration config)
        {
            user_repository = _userService;
            _config = config;
        }


        [HttpGet("[action]")]
        public IEnumerable<User> UserList()
        {
            var userList = user_repository.GetUserList();
            return userList;
        }


        [HttpGet("[action]/{id}")]
        public User GetUserById(int id)
        {
            //ActionResult s = Register();
            return user_repository.GetUserById(id);
        }


		// GET: api/User/GetUserByTel/0914xxxyyzz
		[HttpGet("[action]/{id}", Name = "GetUserByTel")]
        public IActionResult GetUserByTel(string id)
        {
            //string remoteIpAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString() == "::1" ? "127.0.0.1" : Request.HttpContext.Connection.RemoteIpAddress.ToString();

            var user = user_repository.GetUserByTel(id);

            var token = GenerateToken(user);
            return Ok(token);

            //return new OkObjectResult(user);
        }


		[HttpPost("LoginUser/{id}", Name = "LoginUser")]
		public IActionResult LoginUser(int id,User user)
		{
			var xuser = user_repository.GetUserByTel(user.UserTel);
            if (xuser.UserPass == user.UserPass)
            {
                var token = GenerateToken(xuser);
                return Ok(token);
            }
            else
                return null;
		}


		[HttpPost("SignUpUser/{id}", Name = "SignUpUser")]
		public IActionResult SignUpUser(int id, User user)
		{
			var xuser = user_repository.GetUserByTel(user.UserTel);
            if (xuser.UserTel == null)
            {
                user.UserName = "";
				user.UserFamily = "";
				user.UserZipCode = "";
				user.UserAddress = "";

				AddUser(user);
				var token = GenerateToken(user);
                return Ok(token);
            }
            else
                return null;
		}



		[HttpPost("[action]")]
        public User AddUser(User user)
        {
            return user_repository.AddUser(user);
        }


        [HttpPut("[action]")]
        public User UpdateUser(User user)
        {
            return user_repository.UpdateUser(user);
        }


		[HttpPut("[action]")]
		public User UpdatePassword(User user)
		{
			return user_repository.UpdatePassword(user);
		}


		[HttpDelete("[action]/{id}")]
        public bool DeleteUser(int id)
        {
            return user_repository.DeleteUser(id);
        }



        // To generate token
        private string GenerateToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier,user.UserTel),
                new Claim(ClaimTypes.Role,user.UserRole),
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Surname,user.UserFamily),
                new Claim(ClaimTypes.PostalCode,user.UserZipCode),
                new Claim(ClaimTypes.StreetAddress,user.UserAddress),
                new Claim(ClaimTypes.SerialNumber,user.UserPass)
			};
            var token = new JwtSecurityToken(_config["Jwt:Issuer"],
                _config["Jwt:Audience"],
                claims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials);

            //string ss = new JwtSecurityTokenHandler().WriteToken(token);

            //var mm = new JwtSecurityTokenHandler().ReadToken(ss);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }


        //To authenticate user
        private User Authenticate(User user)
        {
            //var currentUser = UserConstants.Users.FirstOrDefault(x => x.Username.ToLower() ==
            //    userLogin.Username.ToLower() && x.Password == userLogin.Password);
            //if (currentUser != null)
            //{
            //    return currentUser;
            //}
            return user;
        }



    }
}
