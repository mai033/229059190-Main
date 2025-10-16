using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Models;
using angularjs2shoppingcart.Security;
namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    [MyAuthorizeAttribute(Roles = "Administrator")]
    public class RoleController : Controller
    {
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        public ActionResult Index()
        {
            @ViewBag.roles = angularjs2shoppingcartEntities.Roles.ToList();
            return View();
        }
        public ActionResult Active(int id)
        {
            Role role = angularjs2shoppingcartEntities.Roles.Find(id);
            role.Status = !role.Status;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Add()
        {
            return View("Add");
        }
        [HttpPost]
        public ActionResult Add(Role role)
        {
            if (ModelState.IsValid)
            {
                if (role.Name!=null && angularjs2shoppingcartEntities.Roles.SingleOrDefault(
                     r => r.Name.Equals(role.Name)) != null)
                {
                    ViewBag.NameError="Role is already exist";
                    return View("Add");
                }else
                {
                    angularjs2shoppingcartEntities.Roles.Add(role);
                    angularjs2shoppingcartEntities.SaveChanges();
                    return RedirectToAction("Index");
                }            
            }else
            {
                return View("Add");
            }
        }
        public ActionResult Edit(int id)
        {
            Role role = angularjs2shoppingcartEntities.Roles.Find(id);
            return View("Edit", role);
          
        }
        [HttpPost]
        public ActionResult Edit(Role role)
        {
             if (ModelState.IsValid)
              {
                angularjs2shoppingcartEntities.Entry(role).State = System.Data.Entity.EntityState.Modified;
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                return View("Edit",role);
            }
        }
        public ActionResult Delete(int id)
        {
            try
            {
                var role = angularjs2shoppingcartEntities.Roles.Find(id);
                angularjs2shoppingcartEntities.Roles.Remove(role);
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                @ViewBag.roles = angularjs2shoppingcartEntities.Roles.ToList();
                ViewBag.Error = "Couldn't delete Role. There are some Accounts using it";
                return View("Index");
            }
            
        }
    }
}