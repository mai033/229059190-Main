using System.Web;
using System.Web.Mvc;

namespace angularjs2shoppingcart_api
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
