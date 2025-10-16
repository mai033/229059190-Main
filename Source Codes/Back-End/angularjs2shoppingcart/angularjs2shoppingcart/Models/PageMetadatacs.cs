using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class PageMetadata
    {
 
        [Required(ErrorMessage = "Name is required")]
        [MinLength(4 , ErrorMessage = "Must be over 4 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Name is required")]
        public string Content { get; set; }
    }
   
    [MetadataType(typeof(PageMetadata))]
    public partial class Page
    {

    }
}