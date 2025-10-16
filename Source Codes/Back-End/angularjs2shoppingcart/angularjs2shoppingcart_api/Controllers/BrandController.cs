using angularjs2shoppingcart_api.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Web.Http;

namespace angularjs2shoppingcart_api.Controllers
{
    [RoutePrefix("api/brand")]
    public class BrandController : ApiController
    {
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("find_all")]
        public HttpResponseMessage findAll()
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var brands = asce.Brands.Where(b => b.Status).Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    status = c.Status
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(brands));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find_by_id/{id}")]
        public HttpResponseMessage findById(int id)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var brand = asce.Brands.Where(b => b.Id == id && b.Status == true).Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    status = c.Status
                }).SingleOrDefault();
                response.Content = new StringContent(JsonConvert.SerializeObject(brand));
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
