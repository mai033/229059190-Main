using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Security;
using angularjs2shoppingcart.Repository;
using angularjs2shoppingcart.Models;
using angularjs2shoppingcart.ViewModel;
using System.IO;
using System.Data.Entity;

namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    [MyAuthorizeAttribute(Roles = "Administrator")]
    public class ProductController : Controller
    {
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        private bool isValidContentType(string contentType)
        {
            return contentType.Equals("image/png") || contentType.Equals("image/gif") || contentType.Equals("image/jpg") || contentType.Equals("image/jpeg");
        }
        private bool isValidContentLength(int contentLength)
        {
            return ((contentLength / 1024) / 1024) < 1; // 1MB
        }
        public ActionResult Index()
        {
            ViewBag.products = angularjs2shoppingcartEntities.Products.ToList();
            return View();
        }

        public ActionResult Active(int id)
        {
            Product product = angularjs2shoppingcartEntities.Products.Find(id);
            product.Status = !product.Status;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Special(int id)
        {
            Product product = angularjs2shoppingcartEntities.Products.Find(id);
            product.Special = !product.Special;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult ProductbyCate(int id)
        {
            ViewBag.products = angularjs2shoppingcartEntities.Products.Where(p => p.CategoryId == id).ToList();
            return View("index");
        }
        public ActionResult Add()
        {
            ProductViewModel productViewModel = new ProductViewModel();
            productViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(ca => ca.ParentId != null).ToList().Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            productViewModel.Brands = angularjs2shoppingcartEntities.Brands.ToList().Select(b => new SelectListItem
            {
                Text = b.Name,
                Value = b.Id.ToString()
            }).ToList();

           
            return View("Add", productViewModel);

        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Add(ProductViewModel productViewModel, HttpPostedFileBase image)
        {
            if (ModelState.IsValid)
            {

                if (image != null)
            {
                if (!isValidContentType(image.ContentType))
                {
                    ViewBag.Error = "Only JPG, JPEG, PNG & GIF files are allowed.";
                    return View("Add");
                }
                else if (!isValidContentLength(image.ContentLength))
                {
                    ViewBag.Error = "Your file is too large.";
                    return View("Add");
                }
                var fileName = Path.GetFileName(image.FileName);
                var path = Server.MapPath("~/Content/admin/image/") + fileName;
                    image.SaveAs(path);
                    productViewModel.Product.Photo = image.FileName;
                }
                else
                {
                    var product = angularjs2shoppingcartEntities.Products.Find(productViewModel.Product.Id);
                    productViewModel.Product.Photo = "no_image.jpg";
                }


                if (angularjs2shoppingcartEntities.Products.SingleOrDefault(p => p.Name.Equals(productViewModel.Product.Name)) != null)
                {
                    ModelState.AddModelError("Product.Name", "Product is already exist");
                    productViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(ca => ca.ParentId != null).ToList().Select(c => new SelectListItem
                    {
                        Text = c.Name,
                        Value = c.Id.ToString()
                    }).ToList();
                    productViewModel.Brands = angularjs2shoppingcartEntities.Brands.ToList().Select(b => new SelectListItem
                    {
                        Text = b.Name,
                        Value = b.Id.ToString()
                    }).ToList();
                    return View("Add", productViewModel);
                }
                productViewModel.Product.PublishDate = DateTime.Now;
                productViewModel.Product.Views = 0;
                productViewModel.Product.Status = true;
                angularjs2shoppingcartEntities.Products.Add(productViewModel.Product);
                angularjs2shoppingcartEntities.SaveChanges();
                 return RedirectToAction("Index");
                }
            
            else
            {
                productViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(ca => ca.ParentId != null).ToList().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();
                productViewModel.Brands = angularjs2shoppingcartEntities.Brands.ToList().Select(b => new SelectListItem
                {
                    Text = b.Name,
                    Value = b.Id.ToString()
                }).ToList();
                return View("Add", productViewModel);
            }

 
        }
            
    
        public ActionResult Edit(int id)
        {
            ProductViewModel productViewModel = new ProductViewModel();
            productViewModel.Product = angularjs2shoppingcartEntities.Products.Find(id);
            productViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(ca => ca.ParentId != null).ToList().Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            productViewModel.Brands = angularjs2shoppingcartEntities.Brands.ToList().Select(b => new SelectListItem
            {
                Text = b.Name,
                Value = b.Id.ToString()
            }).ToList();

            return View("Edit", productViewModel);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(ProductViewModel productViewModel, HttpPostedFileBase image)
        {
            if (ModelState.IsValid)
            {
                if (image != null)
                {
                    if (!isValidContentType(image.ContentType))
                    {
                        ViewBag.Error = "Only JPG, JPEG, PNG & GIF files are allowed.";
                        return View("Edit");
                    }
                    else if (!isValidContentLength(image.ContentLength))
                    {
                        ViewBag.Error = "Your file is too large.";
                        return View("Edit");
                    }
                    var fileName = Path.GetFileName(image.FileName);
                    var path = Server.MapPath("~/Content/admin/image/") + fileName;
                    image.SaveAs(path);
                    productViewModel.Product.Photo = image.FileName;
                }
                else
                {
                    var cate = angularjs2shoppingcartEntities.Products.Find(productViewModel.Product.Id);
                    productViewModel.Product.Photo = cate.Photo;
                }

                var existingEntity = angularjs2shoppingcartEntities.Products.SingleOrDefault(e => e.Id == productViewModel.Product.Id);
                if (productViewModel.Product != null)
                {
                    var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                    attachedEntry.CurrentValues.SetValues(productViewModel.Product);
                }
                else
                {
                    angularjs2shoppingcartEntities.Entry(productViewModel.Product).State = EntityState.Modified; // This should attach entity
                }
                angularjs2shoppingcartEntities.SaveChanges();
               
                return RedirectToAction("Index");
            }
            else
            {
                if (image != null)
                {
                    if (!isValidContentType(image.ContentType))
                    {
                        ViewBag.Error = "Only JPG, JPEG, PNG & GIF files are allowed.";
                        return View("Edit");
                    }
                    else if (!isValidContentLength(image.ContentLength))
                    {
                        ViewBag.Error = "Your file is too large.";
                        return View("Edit");
                    }
                    var fileName = Path.GetFileName(image.FileName);
                    var path = Server.MapPath("~/Content/admin/image/") + fileName;
                    image.SaveAs(path);
                    productViewModel.Product.Photo = image.FileName;
                }
                else
                {
                    var cate = angularjs2shoppingcartEntities.Products.Find(productViewModel.Product.Id);
                    productViewModel.Product.Photo = cate.Photo;
                }
                productViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(ca => ca.ParentId != null).ToList().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();
                productViewModel.Brands = angularjs2shoppingcartEntities.Brands.ToList().Select(b => new SelectListItem
                {
                    Text = b.Name,
                    Value = b.Id.ToString()
                }).ToList();
                return View("Edit", productViewModel);
            }

        }
        public ActionResult Delete(int id)
        {
            try
            {
                var product = angularjs2shoppingcartEntities.Products.Find(id);
                angularjs2shoppingcartEntities.Products.Remove(product);
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ViewBag.products = angularjs2shoppingcartEntities.Products.ToList();
                ViewBag.Error = "Couldn't delete Category Parent";
                return View("Index");
            }
        }
    }
}