using System.Web;
using System.Web.Mvc;

namespace WEBTUYENSINH_BACHNGHE
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
        }
    }
}
