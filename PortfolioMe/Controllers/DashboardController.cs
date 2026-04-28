using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;

namespace PortfolioMe.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly ResumeContext _context;

        public DashboardController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            ViewBag.ProjectCount = _context.Portfolios.Count();
            ViewBag.SkillCount = _context.Skills.Count();
            ViewBag.ExperienceCount = _context.Experiences.Count();
            ViewBag.UnreadMessageCount = _context.Messages.Count(x => !x.IsRead);

            return View();
        }

        public JsonResult GetSkillChart()
        {
            var skills = _context.Skills.Select(x => new
            {
                label = x.Title,
                value = x.Degree
            }).ToList();

            return Json(skills);
        }

        public JsonResult GetMessageMonthly()
        {
            var data = _context.Messages
                .GroupBy(x => x.SendDate.Month)
                .Select(g => new
                {
                    month = g.Key,
                    count = g.Count()
                }).ToList();

            return Json(data);
        }

        public JsonResult GetProjectCategories()
        {
            var data = _context.Portfolios
                .GroupBy(x => x.CategoryId)
                .Select(g => new
                {
                    category = "Category " + g.Key,
                    count = g.Count()
                }).ToList();

            return Json(data);
        }
    }

}
