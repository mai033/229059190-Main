using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.ViewModel
{
    public class CategoryViewModel
    {
        public Category Category { get; set; }
        public List<SelectListItem> Categories
        {
            get; set;
        }
    }
}