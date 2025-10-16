using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class BrandMetadata
    {
 
        [Required(ErrorMessage = "Name is required")]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "Name should between 3 and 15 characters.")]
        public string Name { get; set; }
        
        
    }


    [MetadataType(typeof(BrandMetadata))]
    public partial class Brand
    {

    }
}