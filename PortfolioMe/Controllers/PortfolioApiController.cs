using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;

namespace PortfolioMe.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PortfolioApiController : ControllerBase
    {
        private readonly ResumeContext _context;

        public PortfolioApiController(ResumeContext context)
        {
            _context = context;
        }

        [HttpGet("GetByCategory/{categoryId}")]
        public IActionResult GetByCategory(int categoryId)
        {
            var values = categoryId == 0
                ? _context.Portfolios.ToList()
                : _context.Portfolios.Where(p => p.CategoryId == categoryId).ToList();

            return Ok(values);
        }
    }
}
