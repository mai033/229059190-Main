using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using angularjs2shoppingcart_api.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using angularjs2shoppingcart_api.Util;

namespace angularjs2shoppingcart_api.Controllers
{
    [RoutePrefix("api/account")]
    public class AccountController : ApiController
    {
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("profile/{username}")]
        public HttpResponseMessage profile(string username)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var account = asce.Accounts.Where(a => a.Username.Equals(username)).Select(a => new { 
                    id = a.Id,
                    username = a.Username,
                    password = a.Password,
                    fullName = a.Fullname,
                    email = a.Email
                }).SingleOrDefault();
                response.Content = new StringContent(JsonConvert.SerializeObject(account));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpPost]
        [Route("profile")]
        public HttpResponseMessage profile(AccountEntity accountEntity)
        {
            try
            {
                var currentAccount = asce.Accounts.SingleOrDefault(a => a.Username.Equals(accountEntity.username));
                if (accountEntity.password.Length != 0)
                {
                    currentAccount.Password = Hashing.HashPassword(accountEntity.password);
                }
                currentAccount.Fullname = accountEntity.fullName;
                currentAccount.Email = accountEntity.Email;
                asce.SaveChanges();
                object obj = new {
                    count = 1               
                };
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StringContent(JsonConvert.SerializeObject(obj));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [Route("signup")]
        [HttpPost]
        public HttpResponseMessage signup(AccountEntity accountEntity)
        {
            try
            {
                object result = new object();
                var exists = asce.Accounts.Count(a => a.Username.Equals(accountEntity.username)) == 1;
                if (!exists)
                {                    
                    var account = new Account()
                    {
                        Username = accountEntity.username,
                        Password = Hashing.HashPassword(accountEntity.password),
                        Fullname = accountEntity.fullName,
                        Email = accountEntity.Email,
                        RoleId = 8,
                        Status = true
                    };
                    asce.Accounts.Add(account);
                    asce.SaveChanges();
                    result = new
                    {
                        count = 1
                    };
                }
                else
                {
                    result = new
                    {
                        count = 0
                    };
                }
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StringContent(JsonConvert.SerializeObject(result));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                object result = new
                {
                    count = 0
                };
                var response = new HttpResponseMessage(HttpStatusCode.BadRequest);
                response.Content = new StringContent(JsonConvert.SerializeObject(result));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
        }

        [Route("login")]
        [HttpPost]
        public HttpResponseMessage login(AccountEntity account)
        {
            try
            {
                var account2 = asce.Accounts.SingleOrDefault(a => a.Username.Equals(account.username));
                object result;
                if (account2 != null)
                {
                    if (Hashing.ValidatePassword(account.password, account2.Password))
                    {
                        result = new
                        {
                            count = 1
                        };
                    }
                    else
                    {
                        result = new
                        {
                            count = 0
                        };
                    }
                }
                else
                {
                    result = new
                    {
                        count = 0
                    };
                }
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                response.Content = new StringContent(JsonConvert.SerializeObject(result));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }



    }
}
