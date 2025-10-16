using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
namespace angularjs2shoppingcart.Models
{
    public class AccountMetadata
    {
        [Required(ErrorMessage = "Username is required")]
        [StringLength(15, MinimumLength = 3, ErrorMessage = "Username should between 3 and 15 characters.")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password is required")]
        [MinLength(3, ErrorMessage = "Password should between 3 and 15 characters.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(20, MinimumLength = 3, ErrorMessage = "Fullname should between 3 and 20 characters.")]
        public string Fullname { get; set; }

        [Required(ErrorMessage = "E-mail is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(20, MinimumLength = 10, ErrorMessage = "Email should more than 10 words.")]
        public string Email { get; set; }

        public int RoleId { get; set; }
    }
   
    [MetadataType(typeof(AccountMetadata))]
    public partial class Account
    {

    }
}