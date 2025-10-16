using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Security;
using angularjs2shoppingcart.Models;

using System.Data.Entity;
namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    [MyAuthorizeAttribute(Roles = "Administrator")]
    public class BrandController : Controller
    {
       
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        
        public ActionResult Index()
        {
            @ViewBag.brand = angularjs2shoppingcartEntities.Brands.ToList();
            return View();
        }
        public ActionResult Active(int id)
        {
            Brand brand = angularjs2shoppingcartEntities.Brands.Find(id);
            brand.Status = !brand.Status;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        
        public ActionResult Add()
        { 
                return View("Add");
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Add(Brand brand)
        {
            if (ModelState.IsValid)
            {
                if (angularjs2shoppingcartEntities.Brands.SingleOrDefault(
                  b => b.Name.Equals(brand.Name))!=null)
                {
                    ModelState.AddModelError("Brand.Name", "Name is already exist");
                    return View("Add", brand);
                }else
                {
                    angularjs2shoppingcartEntities.Brands.Add(brand);
                    angularjs2shoppingcartEntities.SaveChanges();
                    return RedirectToAction("Index");
                }
                   
            }else
            {
                return View("Add", brand);
            }
        }

        public ActionResult Edit(int id)
        {
            Brand brand = angularjs2shoppingcartEntities.Brands.Find(id);
            return View("Edit", brand);
        }
     
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(Brand brand)
        {
            if (ModelState.IsValid)
            {
                var existingEntity = angularjs2shoppingcartEntities.Brands.SingleOrDefault(e => e.Id == brand.Id);
                if (brand != null)
                {
                    var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                    attachedEntry.CurrentValues.SetValues(brand);
                }
                else
                {
                    angularjs2shoppingcartEntities.Entry(brand).State = EntityState.Modified; // This should attach entity
                }
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View("Edit");
            }
        }

        public ActionResult Delete(int id)
        {
            try
            {
                var brand = angularjs2shoppingcartEntities.Brands.Find(id);
                angularjs2shoppingcartEntities.Brands.Remove(brand);
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                @ViewBag.brand = angularjs2shoppingcartEntities.Brands.ToList();
                ViewBag.Error = "Couldn't delete. Because there are some products this Brand";
                return View("Index");
            }

        }
       
    }
}