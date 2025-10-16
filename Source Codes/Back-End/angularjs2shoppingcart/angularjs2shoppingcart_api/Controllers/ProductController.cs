using angularjs2shoppingcart_api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;

namespace angularjs2shoppingcart_api.Controllers
{
    [RoutePrefix("api/product")]
    public class ProductController : ApiController
    {
        private AngularJS2ShoppingCartEntities asce = new AngularJS2ShoppingCartEntities();

        [HttpGet]
        [Route("find_all")]
        public HttpResponseMessage findAll()
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find_latest")]
        public HttpResponseMessage findLatest()
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var limit_latest = int.Parse(asce.Settings.SingleOrDefault(s => s.Key.Equals("latest_products")).Value);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status).OrderByDescending(p => p.Id).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).Take(limit_latest).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find_featured")]
        public HttpResponseMessage findFeatured()
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var limit_featured = int.Parse(asce.Settings.SingleOrDefault(s => s.Key.Equals("features_products")).Value);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status == true && p.Special == true).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).Take(limit_featured).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find_most_viewed")]
        public HttpResponseMessage findMostViewed()
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var limit_most_viewed = int.Parse(asce.Settings.SingleOrDefault(s => s.Key.Equals("mosted_view")).Value);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status == true).OrderByDescending(p => p.Views).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).Take(limit_most_viewed).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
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
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var product = asce.Products.Where(p => p.Id == id && p.Status).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).SingleOrDefault();
                response.Content = new StringContent(JsonConvert.SerializeObject(product));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("search_by_category_id/{categoryId}")]
        public HttpResponseMessage searchByCategoryId(int categoryId)
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status == true && p.CategoryId == categoryId).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("search_by_brand_id/{brandId}")]
        public HttpResponseMessage searchByBrandId(int brandId)
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status == true && p.BrandId == brandId).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("search/{keyword}")]
        public HttpResponseMessage search(string keyword)
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var products = asce.Products.Where(p => p.Status == true && p.Name.Contains(keyword)).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }

        [HttpGet]
        [Route("find_best_seller")]
        public HttpResponseMessage findBestSeller()
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var limit_best_seller = int.Parse(asce.Settings.SingleOrDefault(s => s.Key.Equals("best_seller")).Value);
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var groups = asce.OrdersDetails.GroupBy(od => od.ProductId).Select(g => new { 
                    productId = g.Key,
                    sum = g.Sum(od => od.Quantity)
                });
                var products = new List<Product>();
                groups.Take(limit_best_seller).OrderByDescending(g => g.sum).ToList().ForEach(g => {
                    products.Add(asce.Products.SingleOrDefault(p => p.Id == g.productId));
                });
                var result = products.Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(result));
                response.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                return response;
            }
            catch
            {
                return new HttpResponseMessage(HttpStatusCode.BadRequest);
            }
        }


        [HttpGet]
        [Route("search_related_by_category_id/{id}")]
        public HttpResponseMessage findRelatedCategory(int id)
        {
            try
            {
                var base_url_photo = asce.Settings.SingleOrDefault(s => s.Key.Equals("base_url_photo")).Value;
                var response = new HttpResponseMessage(HttpStatusCode.OK);
                var product = asce.Products.SingleOrDefault(p => p.Id == id);
                var products = asce.Products.Where(p => p.Status == true && p.CategoryId == product.CategoryId && p.Id != id).Select(p => new
                {
                    id = p.Id,
                    name = p.Name,
                    description = p.Description,
                    detail = p.Detail,
                    status = p.Status,
                    views = p.Views,
                    categoryId = p.CategoryId,
                    photo = base_url_photo + p.Photo,
                    price = p.Price,
                    quantity = p.Quantity,
                    brandId = p.Brand.Id,
                    special = p.Special
                }).ToList();
                response.Content = new StringContent(JsonConvert.SerializeObject(products));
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
