using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class RoleMetadata
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(16, ErrorMessage = "Must be between 3 and 16 characters", MinimumLength = 3)]
        public string Name { get; set; }
    }
   
    [MetadataType(typeof(RoleMetadata))]
    public partial class Role
    {

    }
}