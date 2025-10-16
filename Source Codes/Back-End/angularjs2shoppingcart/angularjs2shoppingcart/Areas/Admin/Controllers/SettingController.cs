using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Security;
using angularjs2shoppingcart.ViewModel;
using angularjs2shoppingcart.Models;
using System.Data.Entity;

namespace angularjs2shoppingcart.Areas.Admin.Controllers
{
    [MyAuthorizeAttribute(Roles = "Administrator")]
    public class SettingController : Controller
    {
        angularjs2shoppingcartEntities angularjs2shoppingcartEntities = new angularjs2shoppingcartEntities();

        public ActionResult Basic(string name)
        {
            ViewBag.Group = angularjs2shoppingcartEntities.Settings.Where(s => s.Group == name).ToList();
            return View("");
        }
        public ActionResult Api(string name)
        {
            ViewBag.Group = angularjs2shoppingcartEntities.Settings.Where(s => s.Group == name).ToList();
            return View("");
        }

        public ActionResult Paypal(string name)
        {
            ViewBag.Group = angularjs2shoppingcartEntities.Settings.Where(s => s.Group == name).ToList();
            return View("");
        }
        public ActionResult Edit(string key)
        {
            SettingViewModel settingViewModel = new SettingViewModel();
            settingViewModel.Setting = angularjs2shoppingcartEntities.Settings.SingleOrDefault(
                     s => s.Key.Equals(key));
            return View("Edit", settingViewModel);
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult Edit(SettingViewModel settingViewModel)
        {
                angularjs2shoppingcartEntities.Entry(settingViewModel.Setting).State = EntityState.Modified;
                angularjs2shoppingcartEntities.SaveChanges();
                    ViewBag.rs = "Update successfully !!";
            return View("Edit", settingViewModel);
        }


        private static byte[] GetBytes(string str)
        {
            byte[] bytes = new byte[str.Length * sizeof(char)];
            System.Buffer.BlockCopy(str.ToCharArray(), 0, bytes, 0, bytes.Length);
            return bytes;
        }

        private bool isValidContentType(string contentType)
        {
            return contentType.Equals("image/png") || contentType.Equals("image/gif") || contentType.Equals("image/jpg") || contentType.Equals("image/jpeg");
        }
        private bool isValidContentLength(int contentLength)
        {
            return ((contentLength / 1024) / 1024) < 1; // 1MB
        }

    }
}