using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Models;
using angularjs2shoppingcart.ViewModel;
using angularjs2shoppingcart.Security;
using System.IO;

namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    [MyAuthorizeAttribute(Roles = "Administrator")]
    public class CategoryController : Controller
    {
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();

        public ActionResult Logout()
        {
            Session.Remove("username");
            return RedirectToAction("Login", "Account");
        }
        public ActionResult Index()
        {
            ViewBag.categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList();
            return View("Index");
        }

        public ActionResult Add()
        {
            CategoryViewModel categoryViewModel = new CategoryViewModel();
            categoryViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList().Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            return View("Add", categoryViewModel);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Add(CategoryViewModel categoryViewModel)
        {
            if (ModelState.IsValid)
            {
                angularjs2shoppingcartEntities.Categories.Add(categoryViewModel.Category);
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            } if (angularjs2shoppingcartEntities.Categories.Find(categoryViewModel.Category.Name) != null)
            {
                ModelState.AddModelError("Category.Name", "Category is already exist");
                categoryViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();
                return View("Add", categoryViewModel.Category);
            }
            else
            {
                categoryViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();
                return View("Add", categoryViewModel);
            }
        }
        public ActionResult Active(int id)
        {
            Category category = angularjs2shoppingcartEntities.Categories.Find(id);
            category.Status = !category.Status;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {

            CategoryViewModel categoryViewModel = new CategoryViewModel();
            categoryViewModel.Category = angularjs2shoppingcartEntities.Categories.Find(id);
            categoryViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList().Select(c => new SelectListItem
            {
                Text = c.Name,
                Value = c.Id.ToString()
            }).ToList();
            return View("Edit", categoryViewModel);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(CategoryViewModel categoryViewModel)
        {
            if (ModelState.IsValid)
            {
                angularjs2shoppingcartEntities.Entry(categoryViewModel.Category).State = System.Data.Entity.EntityState.Modified;
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                categoryViewModel.Categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList().Select(c => new SelectListItem
                {
                    Text = c.Name,
                    Value = c.Id.ToString()
                }).ToList();
                return View("Edit", categoryViewModel);
            }

        }
        public ActionResult Delete(int id)
        {
            try
            {
                var category = angularjs2shoppingcartEntities.Categories.Find(id);
                angularjs2shoppingcartEntities.Categories.Remove(category);
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ViewBag.categories = angularjs2shoppingcartEntities.Categories.Where(c => c.ParentId == null).ToList();
                ViewBag.Error = "Couldn't delete Category Parent";
                return View("Index");
            }

        }
    }
}