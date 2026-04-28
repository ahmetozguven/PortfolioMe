using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;

namespace PortfolioMe.ViewComponents.DefaultViewComponents
{
    public class _DefaultStatisticComponentPartial:ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultStatisticComponentPartial(ResumeContext context)
        {
            _context = context;
        }
        public IViewComponentResult Invoke()
        {
            ViewBag.v5 = _context.Portfolios.Count();
            ViewBag.v6 = _context.Services.Count();
            ViewBag.v7 = _context.Experiences.Count();
            ViewBag.v8 = _context.Skills.Count();
            ViewBag.v9 = _context.Messages.Count();
            return View();
        }
    }
}
