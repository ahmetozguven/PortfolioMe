using Microsoft.AspNetCore.Mvc;

namespace PortfolioMe.ViewComponents.DefaultViewComponents
{
    public class _DefaultSidebarComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
