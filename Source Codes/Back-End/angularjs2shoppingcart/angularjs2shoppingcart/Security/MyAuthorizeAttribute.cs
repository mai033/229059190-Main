using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using angularjs2shoppingcart.Repository;
using System.Security.Principal;
namespace angularjs2shoppingcart.Security
{
    public class MyAuthorizeAttribute : AuthorizeAttribute
    {
        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (string.IsNullOrEmpty(SimpleSessionPersister.Username))
            {
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { Controller="Error", action="Index"}));
            }
            else
            {
                IAccountRepository iAccountRepository = new AccountRepository();
                MyAuthorize myAuthorize = new MyAuthorize
                {
                    Account = iAccountRepository.find(SimpleSessionPersister.Username), Identity = new GenericIdentity(SimpleSessionPersister.Username)
                };
                if (!myAuthorize.IsInRole(Roles))
                {
                    filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new { Controller = "Error", action = "Index" }));
                }
            }
        }

        }
}