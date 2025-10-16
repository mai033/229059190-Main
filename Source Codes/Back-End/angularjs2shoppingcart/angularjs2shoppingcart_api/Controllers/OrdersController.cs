using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using angularjs2shoppingcart_api.Models;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace angularjs2shoppingcart_api.Controllers
{
    [RoutePrefix("api/order")]
    public class OrdersController : ApiController
    {
        
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("findByUsername/{username}")]
        public HttpResponseMessage findByUsername(string username)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var account = asce.Accounts.SingleOrDefault(a => a.Username.Equals(username));
                var orders = asce.Orders.Where(o => o.UserId == account.Id).AsEnumerable().Select(o => new
                {
                    id = o.Id,
                    name = o.Name,
                    created = o.Creation.ToShortDateString(),
                    status = o.Status,
                    username = o.Account.Username
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(orders));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find/{orderId}")]
        public HttpResponseMessage find(int orderId)
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var order = asce.OrdersDetails.Where(o => o.OrdersId == orderId).Select(o => new
                {
                    id = o.Product.Id,
                    name = o.Product.Name,
                    price = o.Price,
                    quantity = o.Quantity,
                    photo = base_url_photo + o.Product.Photo
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(order));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("sum/{orderId}")]
        public HttpResponseMessage sum(int orderId)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var result = asce.OrdersDetails.Where(o => o.OrdersId == orderId).Sum(o => o.Price * o.Quantity);
                var ob = new { 
                    s = result
                };
                response.Content = new StringContent(JsonConvert.SerializeObject(ob));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [Route("create")]
        [HttpPost]
        public HttpResponseMessage create(OrderEntity orderEntity)
        {
            try
            {   
                var account = asce.Accounts.SingleOrDefault(a => a.Username.Equals(orderEntity.Username));

                // And new Order
                Order order = new Order();
                order.Name = orderEntity.Name;
                order.UserId = account.Id;
                order.Status = "Pending";
                order.Creation = DateTime.Now;
                asce.Orders.Add(order);
                asce.SaveChanges();

                // And orderdetails
                foreach (var ode in orderEntity.OrderDetailEntities)
                {
                    var orderDetail = new OrdersDetail();
                    orderDetail.OrdersId = order.Id;
                    orderDetail.ProductId = ode.ProductId;
                    orderDetail.Price = ode.Price;
                    orderDetail.Quantity = ode.Quantity;
                    asce.OrdersDetails.Add(orderDetail);
                    asce.SaveChanges();
                }

                return new HttpResponseMessage(HttpStatusCode.OK);
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

    }
}
