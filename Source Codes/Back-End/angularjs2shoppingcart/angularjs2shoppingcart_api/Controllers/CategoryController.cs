using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using angularjs2shoppingcart_api.Models;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace angularjs2shoppingcart_api.Controllers
{
    [RoutePrefix("api/category")]
    public class CategoryController : ApiController
    {
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("find_all")]
        public HttpResponseMessage findAll()
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var categories = asce.Categories.Where(c => c.ParentId == null && c.Status).Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    status = c.Status,
                    subcategories = c.Categories1.Select(c1 => new
                    { 
                         id = c1.Id,
                         name = c1.Name,
                         status = c1.Status
                    })
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(categories));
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
                var category = asce.Categories.Where(c => c.Id == id && c.Status).Select(c => new
                {
                    id = c.Id,
                    name = c.Name,
                    status = c.Status,
                    subcategories = c.Categories1.Select(c1 => new
                    {
                        id = c1.Id,
                        name = c1.Name,
                        status = c1.Status
                    })
                }).SingleOrDefault();
                response.Content = new StringContent(JsonConvert.SerializeObject(category));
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
