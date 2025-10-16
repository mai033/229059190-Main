using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Globalization;
using angularjs2shoppingcart.Security;
using angularjs2shoppingcart.Models;
using angularjs2shoppingcart.ViewModel;
using angularjs2shoppingcart.Util;
using System.Data.Entity;
using System.Threading;

namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    
    public class AccountController : Controller
    {
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();
        [MyAuthorizeAttribute(Roles = "Administrator")]
        public ActionResult Index()
        {
            @ViewBag.acc = angularjs2shoppingcartEntities.Accounts.ToList();
            return View();
        }
        public ActionResult Active(int id)
        {
            Account account = angularjs2shoppingcartEntities.Accounts.Find(id);
            account.Status = !account.Status;
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Login()
        {
            return View("Login");
        }
        public ActionResult Logout()
        {
            Session.Remove("username");
            return RedirectToAction("Login", "Account");
        }
        [HttpPost]
        public ActionResult Login(Account account)
        {
            Account acc = angularjs2shoppingcartEntities.Accounts.SingleOrDefault(
                   a => a.Username.Equals(account.Username) && a.RoleId ==7 && a.Status== true);
            if (acc != null)
            {
                if (Hashing.ValidatePassword(account.Password, acc.Password))
                {
                    Session["username"] = acc.Username;
                    return RedirectToAction("Index", "Category");
                }
                else
                {
                    ViewBag.error = "Your Account Invalid or You Are Not Admin";
                    return View("Login"); 
                }
            }
            else
            {
                ViewBag.error = "Your Account Invalid or You Are Not Admin";
                return View("Login");
            }
        }
     
        [MyAuthorizeAttribute(Roles = "Administrator")]
        public ActionResult ProFileAccount(string username)
        {
            AccountViewModel accountViewModel = new AccountViewModel();
            accountViewModel.Account = angularjs2shoppingcartEntities.Accounts.SingleOrDefault(
                   a => a.Username.Equals(username));
            accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Id.ToString()
            }).ToList();

            return View("Profile", accountViewModel);
        }
        [HttpPost]
        public ActionResult ProFileAccount(AccountViewModel accountViewModel)
        {
            if (ModelState.IsValid)
            {
                    accountViewModel.Account.Password = Hashing.HashPassword(accountViewModel.Account.Password);
                var existingEntity = angularjs2shoppingcartEntities.Accounts.SingleOrDefault(e => e.Username == accountViewModel.Account.Username);
                if (accountViewModel.Account != null)
                {
                    var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                    attachedEntry.CurrentValues.SetValues(accountViewModel.Account);
                }
                else
                {
                    angularjs2shoppingcartEntities.Entry(accountViewModel.Account).State = EntityState.Modified; // This should attach entity
                }
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Id.ToString()
                }).ToList();
                return View("Profile", accountViewModel);
            }
        }
            

        [MyAuthorizeAttribute(Roles = "Administrator")]
        public ActionResult Add()
        {
                AccountViewModel accountViewModel = new AccountViewModel();
                accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Id.ToString()
                }).ToList();
                return View("Add", accountViewModel);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Add(AccountViewModel accountViewModel)
        {
            if (ModelState.IsValid)
            {
                if(angularjs2shoppingcartEntities.Accounts.SingleOrDefault(
                   acc => acc.Username.Equals(accountViewModel.Account.Username))!=null)
                {
                    ModelState.AddModelError("Account.Username", "Username is already exist");
                    accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
                    {
                        Text = r.Name,
                        Value = r.Id.ToString()
                    }).ToList();
                    return View("Add", accountViewModel);
                   
                }else
                {
                    accountViewModel.Account.Password = Hashing.HashPassword(accountViewModel.Account.Password);
                    angularjs2shoppingcartEntities.Accounts.Add(accountViewModel.Account);
                    angularjs2shoppingcartEntities.SaveChanges();
                    return RedirectToAction("Index");
                }
                   
            }else
            {
                accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Id.ToString()
                }).ToList();
                return View("Add", accountViewModel);
            }
        }

        [MyAuthorizeAttribute(Roles = "Administrator")]
        public ActionResult Edit(int id)
        {
            AccountViewModel accountViewModel = new AccountViewModel();
            accountViewModel.Account = angularjs2shoppingcartEntities.Accounts.Find(id);
            accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
            {
                Text = r.Name,
                Value = r.Id.ToString()
            }).ToList();
            return View("Edit",accountViewModel);
        }
     
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(AccountViewModel accountViewModel, string username, string password)
        {
            if (ModelState.IsValid)
            {
                accountViewModel.Account.Password = Hashing.HashPassword(accountViewModel.Account.Password);
                var existingEntity = angularjs2shoppingcartEntities.Accounts.SingleOrDefault(e => e.Username == accountViewModel.Account.Username);
                if (accountViewModel.Account != null)
                {
                    var attachedEntry = angularjs2shoppingcartEntities.Entry(existingEntity);
                    attachedEntry.CurrentValues.SetValues(accountViewModel.Account);
                }
                else
                {
                    angularjs2shoppingcartEntities.Entry(accountViewModel.Account).State = EntityState.Modified; // This should attach entity
                }
                angularjs2shoppingcartEntities.SaveChanges();
                return RedirectToAction("Index");
            }
            else
            {
                accountViewModel.Roles = angularjs2shoppingcartEntities.Roles.ToList().Select(r => new SelectListItem
                {
                    Text = r.Name,
                    Value = r.Id.ToString()
                }).ToList();
                return View("Edit", accountViewModel);
            }
        }

        public ActionResult Delete(int id)
        {

            var account = angularjs2shoppingcartEntities.Accounts.Find(id);
            angularjs2shoppingcartEntities.Accounts.Remove(account);
            angularjs2shoppingcartEntities.SaveChanges();
            return RedirectToAction("Index");
        }
        private static byte[] GetBytes(string str)
        {
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }
    }
}