using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.ViewModel
{
    public class AccountViewModel
    {
        public Account Account { get; set; }
        public List<SelectListItem> Roles
        {
            get;set;
        }
    }
}