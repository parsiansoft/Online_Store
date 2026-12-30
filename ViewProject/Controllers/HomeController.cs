using System;
using System.Net;
using System.Net.Http;

using System.Text;
using System.Text.Json;

using System.Diagnostics;
using System.Security.Claims;
using System.Security.Principal;
using System.IdentityModel.Tokens.Jwt;
using System.Collections.Specialized;
using static System.Net.WebRequestMethods;
using System.Globalization;

using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.CSharp;

using ViewProject.Models;
using Newtonsoft.Json;




namespace ViewProject.Controllers
{
	public class HomeController : Controller
	{
		//return RedirectToAction("Action_Name"); ==> In This Controller , Change Browser URL
		//return RedirectToAction("Action_Name" , "Controller_Name"); ==> In Special Controller , Change Browser URL
		//return View(); ==> This View , with no URL change
		//return View("View_Name"); ==> In Special View , with no URL change

		//private readonly string UserServiceURL = "http://localhost:8081/api"; //"http://localhost:5035/api";
		//private readonly string ProductServiceURL = "http://localhost:8080/api"; //"http://localhost:5045/api";
		//private readonly string PaymentServiceURL = "http://localhost:8082/api"; //"http://localhost:5055/api";
		
		private readonly string UserServiceURL ="http://user-container:8080/api";
		private readonly string ProductServiceURL ="http://product-container:8080/api";
		private readonly string PaymentServiceURL ="http://payment-container:8080/api";

		PersianCalendar pc = new PersianCalendar();

		private readonly ILogger<HomeController> _logger;

		public HomeController(ILogger<HomeController> logger)
		{
			_logger = logger;
		}


		public IActionResult Home()
		{
			return View();
		}


		public IActionResult Logout()
		{
			HttpContext.Session.Clear();
			return View();
		}



		public IActionResult Login(User user)
		{
			try
			{
				string UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel != "-1" && UserTel.Length > 0) return RedirectToAction("Profile");

				HttpContext.Session.SetString("UserTel", "-1");
				HttpContext.Session.SetString("UserRole", "-1");
				@ViewBag.State = "-1";

				if (user.UserTel != null)
				{
					string jsonMessage = JsonConvert.SerializeObject(user, Formatting.Indented);

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Post, UserServiceURL + "/Users/LoginUser/1");
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							// مقدار توکن
							string Token_String = response.Content.ReadAsStringAsync().Result;
							User User_Info = GetUserFromToken(Token_String);

							HttpContext.Session.SetString("UserTel", User_Info.UserTel);
							HttpContext.Session.SetString("UserRole", User_Info.UserRole);

							@ViewBag.UserTel = user.UserTel;
							@ViewBag.UserRole = user.UserRole;

							@ViewBag.State = "1";
							return RedirectToAction("Profile");
							//if( @ViewBag.UserRole == "User") return RedirectToAction("Store");
							//if (@ViewBag.UserRole == "Admin") return RedirectToAction("Product_List");

						}
						else
						{
							@ViewBag.State = "0";
							return View();
						}

					}
				}
				return View();
			}
			catch
			{
				return View();
			}

		}

		public IActionResult Profile(string id,User user)
		{
			try
			{
				string UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel == "-1" || UserTel.Length == 0)
					return RedirectToAction("Login");

					
				@ViewBag.xUser = @ViewBag.xAdmin = @ViewBag.Guess = "display:none;";
				@ViewBag.UserTel = HttpContext.Session.GetString("UserTel");
				@ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
				@ViewBag.xHide = "";
				

				if (UserTel != "-1" && UserTel.Length != 0 && UserTel != null)
				{
					if (@ViewBag.UserRole == "User") @ViewBag.xUser = ""; else @ViewBag.xAdmin = "";
					@ViewBag.Guess = "";
				}


				string jsonMessage = "";
				string tmp = "";

				if (user.UserTel == null)
					@ViewBag.State = "-1";
				else
				{
					jsonMessage = JsonConvert.SerializeObject(user, Formatting.Indented);

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Put, UserServiceURL + "/Users/UpdateUser");
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							// مقدار توکن
							@ViewBag.State = "1";
						}
						else
						{
							@ViewBag.State = "0";
						}
						//return RedirectToAction("Profile");
					}
				}

				@ViewBag.xbutton = "<input id='Reg_btn' type='submit' value='ذخیـره اطلاعات' style='margin-top:0px;' onclick='document.getElementById(\"form_loader\").style.display=\"\";' />";
				if(id != null)
					if( @ViewBag.UserRole == "Admin" && id != "")
						{
							@ViewBag.UserTel = id;
							@ViewBag.xbutton = "";
						}
							
				using (var wb = new WebClient())
				{
					User this_user = new User();
					this_user.UserTel = @ViewBag.UserTel;

					jsonMessage = JsonConvert.SerializeObject(this_user, Formatting.Indented);
					tmp = "";

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						
								
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Get, UserServiceURL + "/Users/GetUserByTel/" + @ViewBag.UserTel);
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							// Do something here
							// مقدار توکن
							string Token_String = response.Content.ReadAsStringAsync().Result;
							this_user = GetUserFromToken(Token_String);

							@ViewBag.UserName = this_user.UserName;
							@ViewBag.UserFamily = this_user.UserFamily;
							@ViewBag.UserAddress = this_user.UserAddress;
							@ViewBag.UserZipCode = this_user.UserZipCode;
							@ViewBag.UserPass = this_user.UserPass;

							//@ViewBag.State = "1";
						}
						else
						{
							return RedirectToAction("Login");
						}
					}
				}
				return View();
			}
			catch
			{
				return View();
			}
		}

		public IActionResult Register(string Hidden_State, User user)
		{
			try
			{
				@ViewBag.State = "-1";

				if (user.UserTel != null)
				{
					string jsonMessage = JsonConvert.SerializeObject(user, Formatting.Indented);

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Post, UserServiceURL + "/Users/SignUpUser/1");
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							// مقدار توکن
							//string rr = response.Content.ReadAsStringAsync().Result;
							// Do something here
							@ViewBag.State = "1";
						}
						else
						{
							@ViewBag.State = "0";
						}
					}
				}
				return View();
			}
			catch
			{
				return View();
			}
		}

		public IActionResult Product(string ProID, Product product)
		{
			try
			{
				string UserTel = @ViewBag.UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel == "-1" || UserTel.Length == 0)
					return RedirectToAction("Login");


				@ViewBag.State = "-1";

				if (ProID == null)
				{
					if (product.ProductName != null)
					{
						string jsonMessage = JsonConvert.SerializeObject(product, Formatting.Indented);

						// Make POST call
						using (HttpClient client = new HttpClient())
						{
							HttpRequestMessage requestMessage = new
							HttpRequestMessage(HttpMethod.Post, ProductServiceURL + "/Products/AddProduct");
							requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
							HttpResponseMessage response = client.SendAsync(requestMessage).Result;
							if (response.StatusCode == System.Net.HttpStatusCode.OK)
							{
								@ViewBag.State = "1";
							}
							else
							{
								@ViewBag.State = "0";
							}
						}
					}
				}
				else
				{
					if (product.ProductName == null)
					{
						string jsonMessage = JsonConvert.SerializeObject(product, Formatting.Indented);

						// Make POST call
						using (HttpClient client = new HttpClient())
						{
							HttpRequestMessage requestMessage = new
							HttpRequestMessage(HttpMethod.Get, ProductServiceURL + "/Products/GetProductById/" + ProID);
							requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
							HttpResponseMessage response = client.SendAsync(requestMessage).Result;
							if (response.StatusCode == System.Net.HttpStatusCode.OK)
							{
								string Token_String = response.Content.ReadAsStringAsync().Result;
								Token_String = Token_String.Replace("{", "").Replace("}", "").Replace("\"", "");
								Token_String = Token_String.Replace("productId:", "").Replace("productName:", "").Replace("productDescription:", "").Replace("productCategory:", "").Replace("productPrice:", "").Replace("productStock:", "").Replace("productUser:", "");

								@ViewBag.ProID = Token_String.Split(",")[0];
								@ViewBag.ProductName = Token_String.Split(",")[1];
								@ViewBag.ProductDescription = Token_String.Split(",")[2];
								@ViewBag.ProductCategory = Token_String.Split(",")[3];
								@ViewBag.ProductPrice = Token_String.Split(",")[4];
								@ViewBag.ProductStock = Token_String.Split(",")[5];
								@ViewBag.ProductUser = Token_String.Split(",")[6];

								//@ViewBag.State = "1";
							}
							else
							{
								//@ViewBag.State = "0";
							}
						}
					}
					else
					{
						product.ProductId = Convert.ToInt32(ProID);
						string jsonMessage = JsonConvert.SerializeObject(product, Formatting.Indented);

						// Make POST call
						using (HttpClient client = new HttpClient())
						{
							HttpRequestMessage requestMessage = new
							HttpRequestMessage(HttpMethod.Put, ProductServiceURL + "/Products/UpdateProduct");
							requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
							HttpResponseMessage response = client.SendAsync(requestMessage).Result;
							if (response.StatusCode == System.Net.HttpStatusCode.OK)
							{
								@ViewBag.State = "1";
							}
							else
							{
								@ViewBag.State = "0";
							}
						}
					}
				}

				return View();
			}
			catch
			{
				return View();
			}
		}

		public IActionResult Product_List(string Hidden_State, string Hidden_Tel, string Add_Product, string Delete_Product)
		{
			try
			{

				string UserTel = @ViewBag.UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel == "-1" || UserTel.Length == 0)
					return RedirectToAction("Login");

				//if (Add_Product != null)
				//{
				//	if (Add_Product == "1")
				//	{
				//		@ViewBag.UserTel = Hidden_Tel;
				//		@ViewBag.State = "-1";
				//		return View("Product");
				//	}
				//}

				if (Delete_Product != null)
				{
					if (Delete_Product != "-1")
					{
						// Make POST call
						using (HttpClient client = new HttpClient())
						{
							HttpRequestMessage requestMessage = new
							HttpRequestMessage(HttpMethod.Delete, ProductServiceURL + "/Products/DeleteProduct/" + Delete_Product);
							//requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
							HttpResponseMessage response = client.SendAsync(requestMessage).Result;
							if (response.StatusCode == System.Net.HttpStatusCode.OK)
							{ }
							else
							{ }
						}

						@ViewBag.State = "-1";
						return RedirectToAction("Product_List");
					}
				}

				using (var wb = new WebClient())
				{

					Product product = new Product();

					string jsonMessage = JsonConvert.SerializeObject(product, Formatting.Indented);
					string tmp = "";

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Get, ProductServiceURL + "/Products/ProductList");
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{

							string tt = response.Content.ReadAsStringAsync().Result;
							string[] mm = tt.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");

							for (int i = mm.Length - 1 ; i > -1; i--)
							{
								mm[i] = mm[i].Replace("productId:", "").Replace("productName:", "").Replace("productDescription:", "").Replace("productCategory:", "").Replace("productPrice:", "").Replace("productStock:", "").Replace("productUser:", "");
								string xid = mm[i].Split(",")[0];
								   
								mm[i] = mm[i].Split(",")[0] + "," + mm[i].Split(",")[1] + "," + "<img style='width:32px;height:32px;' src='../../Content/Assets/Image/" + ((mm[i].Split(",")[2] == "")? "empty" : mm[i].Split(",")[2]) + ".jpg'/>" + "," + mm[i].Split(",")[3] + "," + mm[i].Split(",")[4] + "," + mm[i].Split(",")[5] + "," + mm[i].Split(",")[6];    
								mm[i] = "<tr><td>" + mm[i].Replace(",", "</td><td>") + "</td><td> <a alt='حذف' style='color:darkred; font-size:14px; font-family:\"fontawesome\";' onclick='Delete_Product(" + xid + ");'>  </a> &nbsp;|&nbsp; <a alt='ویرایش' style='color:darkgreen; font-size:14px; font-family:\"fontawesome\";' href='Product?ProID=" + xid + "'>  </a> </td></tr>";
								//mm[i] = mm[i].Replace("{", "").Replace("}", "");
								tmp += mm[i];
							}

						}
						else
						{

						}
					}

					@ViewBag.xTable = tmp;
				}
				return View();
			}
			catch
			{
				return View();
			}

		}

		public IActionResult Purches_List()
		{
			try
			{
				string UserTel = @ViewBag.UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel == "-1" || UserTel.Length == 0)
					return RedirectToAction("Login");


				@ViewBag.xUser = @ViewBag.xAdmin = @ViewBag.Guess = "display:none;";
				@ViewBag.UserTel = HttpContext.Session.GetString("UserTel");
				@ViewBag.UserRole = HttpContext.Session.GetString("UserRole");

				@ViewBag.Title="خریدها";
				if(@ViewBag.UserRole == "Admin") @ViewBag.Title="فروش ها";
				
				if (UserTel != "-1" && UserTel.Length != 0 && UserTel != null)
				{
					if (@ViewBag.UserRole == "User") @ViewBag.xUser = ""; else @ViewBag.xAdmin = "";
					@ViewBag.Guess = "";
				}

				int cost = 0;
				string UserRole = HttpContext.Session.GetString("UserRole") ?? "-1";

				using (var wb = new WebClient())
				{

					User_Purch user_purch = new User_Purch();

					string jsonMessage = JsonConvert.SerializeObject(user_purch, Formatting.Indented);
					string tmp = "";

					// Make POST call
					using (HttpClient client = new HttpClient())
					{


						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Get, PaymentServiceURL + "/Payment/" + ((UserRole == "Admin") ? "GetUserPurchList" : "GetPurchByUser/" + UserTel));
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{

							string tt = response.Content.ReadAsStringAsync().Result;
							string[] mm = tt.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");

							for (int i = mm.Length - 1 ; i > -1; i--)
							{
								mm[i] = mm[i].Replace("purchId:", "").Replace("userTel:", "@").Replace("productId:", "").Replace("productName:", "").Replace("productCategory:", "").Replace("productPrice:", "").Replace("purchDate:", "").Replace("purchTime:", "");
								cost += (Convert.ToInt32(mm[i].Split(",")[5]) > 0) ? Convert.ToInt32(mm[i].Split(",")[5]) : 0;
								string xid = mm[i].Split(",")[0];
								
								if(@ViewBag.UserRole == "Admin") 
									mm[i] = mm[i].Replace("@"," <a href='Profile?id=" + mm[i].Split(",")[1].Replace("@","") + "' style='color:blue; font-size:14px; font-family:Fontawesome;'></a> ");
								else
									mm[i] = mm[i].Replace("@","");
									
								mm[i] = "<tr><td>" + mm[i].Replace(",", "</td><td>") + "</td><td>1</td></tr>";
								tmp += mm[i];
							}

						}
						else
						{

						}
					}
					@ViewBag.Cost = cost;
					@ViewBag.xTable = tmp;
				}
				return View();
			}
			catch
			{
				return View();
			}
		}


		public IActionResult Shopping_Cart(string Purches_Cart, string Delete_Cart)
		{
			try
			{
				string UserTel = @ViewBag.UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				if (UserTel == "-1" || UserTel.Length == 0)
					return RedirectToAction("Login");

				string Today = pc.GetYear(DateTime.Now) + "/" + pc.GetMonth(DateTime.Now) + "/" + pc.GetDayOfMonth(DateTime.Now);
				string ToNow = pc.GetHour(DateTime.Now) + ":" + pc.GetMinute(DateTime.Now) + ":" + pc.GetSecond(DateTime.Now);

				if (Delete_Cart != null)
				{
					if (Delete_Cart != "-1")
					{
						// Make POST call
						using (HttpClient client = new HttpClient())
						{
							HttpRequestMessage requestMessage = new
							HttpRequestMessage(HttpMethod.Delete, PaymentServiceURL + "/Payment/DeleteCartById/" + Delete_Cart);
							//requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
							HttpResponseMessage response = client.SendAsync(requestMessage).Result;
							if (response.StatusCode == System.Net.HttpStatusCode.OK)
							{ }
							else
							{ }
						}

						@ViewBag.State = "-1";
						return RedirectToAction("Shopping_Cart");
					}
				}


				using (var wb = new WebClient())
				{

					User_Cart user_cart = new User_Cart();
					User_Purch user_purch = new User_Purch();
					Product tmp_product = new Product();

					string json_cart = JsonConvert.SerializeObject(user_cart, Formatting.Indented);
					string json_purch = JsonConvert.SerializeObject(user_purch, Formatting.Indented);
					string json_product = JsonConvert.SerializeObject(tmp_product, Formatting.Indented);
					string tmp = "";
					@ViewBag.lost = "";
					bool Finish_Flag = false;

					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						string temp_product = "", temp_cart = "";
						string[] mm = "".Split(","); //Payment_Cart
						string[] nn = "".Split(","); //Product_List
						string[] kk = "".Split(","); //Purches_Cart
						int cost = 0;

						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Get, ProductServiceURL + "/Products/ProductList");
						requestMessage.Content = new StringContent(json_product, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							temp_product = response.Content.ReadAsStringAsync().Result;
							nn = temp_product.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");
							for (int i = nn.Length - 1 ; i > -1; i--)
							{
								nn[i] = nn[i].Replace("productId:", "").Replace("productName:", "").Replace("productDescription:", "").Replace("productCategory:", "").Replace("productPrice:", "").Replace("productStock:", "").Replace("productUser:", "");
							}
						}

						requestMessage = new
						HttpRequestMessage(HttpMethod.Get, PaymentServiceURL + "/Payment/GetCartByUser/" + UserTel);
						requestMessage.Content = new StringContent(json_cart, Encoding.UTF8, "application/json");
						response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{

							temp_cart = response.Content.ReadAsStringAsync().Result;
							mm = temp_cart.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");
							kk = temp_cart.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");

							Finish_Flag = false;
							for (int i = mm.Length - 1 ; i > -1; i--)
							{
								mm[i] = mm[i].Replace("cartId:", "").Replace("userTel:", "").Replace("productId:", "");
								kk[i] = mm[i];

								for (int j = nn.Length - 1 ; j > -1; j--)
								{
									if (mm[i].Split(",")[2] == nn[j].Split(",")[0])
									{
										cost += (Convert.ToInt32(nn[j].Split(",")[5]) > 0) ? Convert.ToInt32(nn[j].Split(",")[4]) : 0;
										mm[i] += ("," + nn[j].Split(",")[1] + "," + nn[j].Split(",")[3] + "," + ((Convert.ToInt32(nn[j].Split(",")[5]) > 0) ? nn[j].Split(",")[4] : "<span style='color:red;'>اتمام موجودی</span>"));
										kk[i] += ("," + nn[j].Split(",")[1] + "," + nn[j].Split(",")[3] + "," + nn[j].Split(",")[4] + "," + nn[j].Split(",")[5]);
									}
								}


								if (Purches_Cart != null && Purches_Cart != "-1")
								{
									if (Convert.ToInt32(kk[i].Split(",")[6]) > 0)
									{
										requestMessage = new HttpRequestMessage(HttpMethod.Put, ProductServiceURL + "/Products/Sell_Product/" + kk[i].Split(",")[2]);
										response = client.SendAsync(requestMessage).Result;
										if (response.Content.ReadAsStringAsync().Result.Replace("[", "").Replace("{", "").Replace("]", "").Replace("}", "").Replace("\"", "").ToLower() == "true")
										{
											requestMessage = new HttpRequestMessage(HttpMethod.Delete, PaymentServiceURL + "/Payment/DeleteCartById/" + kk[i].Split(",")[0]);
											response = client.SendAsync(requestMessage).Result;

											user_purch = new User_Purch();
											user_purch.UserTel = kk[i].Split(",")[1];
											user_purch.ProductId = Convert.ToInt32(kk[i].Split(",")[2]);
											user_purch.ProductName = kk[i].Split(",")[3];
											user_purch.ProductCategory = kk[i].Split(",")[4];
											user_purch.ProductPrice = Convert.ToInt32(kk[i].Split(",")[5]);
											user_purch.PurchDate = Today;
											user_purch.PurchTime = ToNow;

											json_purch = JsonConvert.SerializeObject(user_purch, Formatting.Indented);
											requestMessage = new HttpRequestMessage(HttpMethod.Post, PaymentServiceURL + "/Payment/AddPurch");
											requestMessage.Content = new StringContent(json_purch, Encoding.UTF8, "application/json");
											response = client.SendAsync(requestMessage).Result;
										}
									}
									else
									{
										Finish_Flag = true;
										string xid = mm[i].Split(",")[0];
										mm[i] = "<tr><td>" + mm[i].Replace(",", "</td><td>") + "</td><td>1</td><td> <a alt='حذف' style='color:darkred; font-size:14px; font-family:\"fontawesome\";' onclick='Delete_Cart(" + xid + ");'>  </a> </td></tr>";
										tmp += mm[i];
									}
								}
								else
								{
									string xid = mm[i].Split(",")[0];
									mm[i] = "<tr><td>" + mm[i].Replace(",", "</td><td>") + "</td><td>1</td><td> <a alt='حذف' style='color:darkred; font-size:14px; font-family:\"fontawesome\";' onclick='Delete_Cart(" + xid + ");'>  </a> </td></tr>";
									tmp += mm[i];
								}
							}
							@ViewBag.Cost = cost;

						}
						else
						{

						}
					}


					@ViewBag.xTable = tmp;


					if (Purches_Cart != null && Purches_Cart != "-1")
						if (Finish_Flag == false)
							return RedirectToAction("Purches_List");
						else
						{
							@ViewBag.Cost = 0;
							return View();
						}


				}
				return View();
			}
			catch
			{
				return View();
			}

		}


		public IActionResult Store(string Cat, string Search, User_Cart user_cart)
		{
			try
			{
				string UserTel = @ViewBag.UserTel = HttpContext.Session.GetString("UserTel") ?? "-1";
				//if (UserTel == "-1" || UserTel.Length == 0)
				//return RedirectToAction("Login");

				@ViewBag.xUser = @ViewBag.xAdmin = @ViewBag.Guess = "display:none;";
				@ViewBag.UserTel = HttpContext.Session.GetString("UserTel");
				@ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
				@ViewBag.State = "-1";


				if (UserTel != "-1" && UserTel.Length != 0 && UserTel != null)
				{
					if (@ViewBag.UserRole == "User") @ViewBag.xUser = ""; else @ViewBag.xAdmin = "";
					@ViewBag.Guess = "";
				}


				if (user_cart.ProductId != null)
				{
					if (UserTel == "-1" || UserTel.Length == 0) return RedirectToAction("Login");

					string jsonMessage = JsonConvert.SerializeObject(user_cart, Formatting.Indented);
					string tmp = "";

					using (HttpClient client = new HttpClient())
					{
						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Post, PaymentServiceURL + "/Payment/AddCart");
						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{
							@ViewBag.State = "1";
						}
						else
						{
							@ViewBag.State = "0";
						}
					}

				}

				using (var wb = new WebClient())
				{
					Product product = new Product();

					string jsonMessage = JsonConvert.SerializeObject(product, Formatting.Indented);
					string tmp = "";


					// Make POST call
					using (HttpClient client = new HttpClient())
					{
						string param = "ProductList";
						if (Cat != null) if (Cat.Length > 0) param = "GetProductByCategory/" + Cat;
						if (Search != null) if (Search.Length > 0) param = "SearchProductByName/" + Search;

						HttpRequestMessage requestMessage = new
						HttpRequestMessage(HttpMethod.Get, ProductServiceURL + "/Products/" + param);


						requestMessage.Content = new StringContent(jsonMessage, Encoding.UTF8, "application/json");
						HttpResponseMessage response = client.SendAsync(requestMessage).Result;
						if (response.StatusCode == System.Net.HttpStatusCode.OK)
						{

							string tt = response.Content.ReadAsStringAsync().Result;
							string[] mm = tt.Replace("[{", "").Replace("}]", "").Replace("\"", "").Split("},{");

							for (int i = mm.Length - 1 ; i > -1; i--)
							{
								mm[i] = mm[i].Replace("productId:", "").Replace("productName:", "").Replace("productDescription:", "").Replace("productCategory:", "").Replace("productPrice:", "").Replace("productStock:", "").Replace("productUser:", "");
								string xid = mm[i].Split(",")[0];

								string style = "", path = ""; ;
								if (@ViewBag.UserRole == "Admin")
									style = "background-color:#c5c5c5;";
								else
								{
									if (Convert.ToInt32(mm[i].Split(",")[5]) > 0)
										path = "document.getElementById(\"ProductId\").value=\"" + xid + "\";  document.getElementById(\"Redir_btn\").click();";
								}
							
								mm[i] = "<div class='product'><img src='../../Content/Assets/Image/" + ((mm[i].Split(",")[2] == "")? "empty" : mm[i].Split(",")[2]) + ".jpg'/><span class='title'> " + mm[i].Split(",")[1] + " </span> | <span class='cost'> " + mm[i].Split(",")[4] + " ریال</span></br><span class='cost'>موجودی : " + mm[i].Split(",")[5] + " عدد</span><input type='button' style='margin-top:5px;" + style + "' value=' افزودن به سبد' onclick='" + path + "'/></div>";

								//mm[i] = mm[i].Replace("{", "").Replace("}", "");
								tmp += mm[i];
							}

						}
						else
						{

						}
					}

					@ViewBag.xTable = tmp;

				}
				return View();
			}
			catch
			{
				return View();
			}
		}



		//private void Manage_Session()
		//{
		//Add String Value Session
		//HttpContext.Session.SetString("Key","Value");
		//ViewBag.Key = HttpContext.Session.GetString("Key");
		//string? Key = HttpContext.Session.GetString("Key");

		//Add Int Value Session
		//HttpContext.Session.SetInt32("Key",10);
		//ViewBag.Key = HttpContext.Session.GetInt32("Key");
		//Int32? Key = HttpContext.Session.GetString("Key");
		//Int32? Key = HttpContext.Session.GetInt32("UserId") ?? 0;

		//Delete Session
		//HttpContext.Session.Remove("Key");

		// Clear All Sessions
		//HttpContext.Session.Clear();
		//}


		//Add to View Form ==> @using Microsoft.AspNetCore.Http 
		//Use ==> @Context.Session.GetString("Key")
		//Use ==> @ViewBag.Key
		//@RenderBody() ==> Load Layout : Header , Footer , (Static Places)
		//@RenderSection() ==> Load Layout : with special Script for each View


		private User GetUserFromToken(string token)
		{
			var tokenHandler = new JwtSecurityTokenHandler();

			// تبدیل رشته Token به شیء JwtSecurityToken
			var jwtToken = tokenHandler.ReadJwtToken(token);

			// ایجاد یک شیء از کلاس User
			User user = new User();

			// استخراج شماره تلفن کاربر
			user.UserTel = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

			// استخراج نقش کاربر
			user.UserRole = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

			user.UserName = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.Name)?.Value;

			user.UserFamily = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.Surname)?.Value;

			user.UserZipCode = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.PostalCode)?.Value;

			user.UserAddress = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.StreetAddress)?.Value;

			user.UserPass = jwtToken.Claims
				.FirstOrDefault(c => c.Type == ClaimTypes.SerialNumber)?.Value;

			return user;
		}

	}

}