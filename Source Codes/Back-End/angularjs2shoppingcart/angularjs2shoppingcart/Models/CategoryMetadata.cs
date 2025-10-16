using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class CategoryMetadata
    {
 
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
        
        
    }


    [MetadataType(typeof(CategoryMetadata))]
    public partial class Category
    {

    }
}