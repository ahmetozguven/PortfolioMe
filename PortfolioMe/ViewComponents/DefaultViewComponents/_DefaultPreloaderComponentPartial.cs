using Microsoft.AspNetCore.Mvc;

namespace PortfolioMe.ViewComponents.DefaultViewComponents
{
    public class _DefaultPreloaderComponentPartial:ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
