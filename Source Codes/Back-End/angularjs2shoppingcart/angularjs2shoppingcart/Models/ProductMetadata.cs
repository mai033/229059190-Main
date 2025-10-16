using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class ProductMetadata
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Name should between 3 and 20 characters.")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [MaxLength(500, ErrorMessage = "Description should be less than 500 characters.")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Detail is required")]
        [MaxLength(1000, ErrorMessage = "Detail should be less than 1000 characters.")]
        public string Detail { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public decimal Price { get; set; }
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Please enter valid integer Number")]
        public int Quantity { get; set; }
    }
   
    [MetadataType(typeof(ProductMetadata))]
    public partial class Product
    {

    }
}