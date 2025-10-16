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
    [RoutePrefix("api/setting")]
    public class SettingController : ApiController
    {
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("find_by_key/{key}")]
        public HttpResponseMessage findById(string key)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var setting = asce.Settings.Where(c => c.Key.Equals(key)).Select(c => new
                {
                    id = c.Id,
                    key = c.Key,
                    value = c.Value,
                    group = c.Group
                }).SingleOrDefault();
                response.Content = new StringContent(JsonConvert.SerializeObject(setting));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("group/{groupName}")]
        public HttpResponseMessage findByGroup(string groupName)
        {
            try
            {
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var setting = asce.Settings.Where(c => c.Group.Equals(groupName)).Select(c => new
                {
                    id = c.Id,
                    key = c.Key,
                    value = c.Value,
                    group = c.Group
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(setting));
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
