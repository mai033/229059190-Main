using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web;
using angularjs2shoppingcart.Models;
namespace angularjs2shoppingcart.Security
{
    public class MyAuthorize : IPrincipal
    {
            public Account Account
        {
            get;
            set;
        }
        public IIdentity Identity
        {
            get;
            set;
        }

        public bool IsInRole(string role)
        {
            var roles = role.Split(new char[] { ',' });
            return roles.Any(r => Account.Role.Name.Contains(r));
        }
    }
}