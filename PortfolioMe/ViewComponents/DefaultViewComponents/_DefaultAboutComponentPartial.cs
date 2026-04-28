using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;

namespace PortfolioMe.ViewComponents.DefaultViewComponents
{
    public class _DefaultAboutComponentPartial:ViewComponent
    {
        private readonly ResumeContext _context;

        public _DefaultAboutComponentPartial(ResumeContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            var value=_context.Abouts.FirstOrDefault();
            return View(value);  
        }
    }
}
