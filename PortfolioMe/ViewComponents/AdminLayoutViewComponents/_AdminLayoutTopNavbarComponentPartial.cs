using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;

namespace PortfolioMe.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutTopNavbarComponentPartial : ViewComponent
    {
        private readonly ResumeContext _context;

        public _AdminLayoutTopNavbarComponentPartial(ResumeContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.ProjectCount = _context.Portfolios.Count();
            ViewBag.UnreadMessageCount = _context.Messages.Count(x => !x.IsRead);
            return View();
        }
    }
}
