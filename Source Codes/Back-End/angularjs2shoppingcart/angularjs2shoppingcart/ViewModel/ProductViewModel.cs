using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using angularjs2shoppingcart.Models;
using System.Web.Mvc;
using System.Collections.Generic;

namespace angularjs2shoppingcart.ViewModel
{
    public class ProductViewModel
    {
        public Product Product { get; set; }
        public List<SelectListItem> Categories { get; set; }
        public List<SelectListItem> Brands { get; set; }
    }
}