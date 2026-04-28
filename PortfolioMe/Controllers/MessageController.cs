using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioMe.Context;
using PortfolioMe.Entities;

namespace PortfolioMe.Controllers
{
    [Authorize]
    public class MessageController : Controller
    {
        private readonly ResumeContext _context;

        public MessageController(ResumeContext context)
        {
            _context = context;
        }

        public IActionResult MessageList()
        {
            var values = _context.Messages.ToList();
            return View(values);
        }

        [HttpPost]
        public IActionResult MarkAsRead([FromBody] MarkAsReadDto dto)
        {
            var message = _context.Messages.Find(dto.Id);
            if (message == null)
                return Json(new { success = false });

            message.IsRead = true;
            _context.SaveChanges();

            return Json(new { success = true });
        }

        public IActionResult Delete(int id)
        {
            var message = _context.Messages.Find(id);
            if (message == null)
                return RedirectToAction("MessageList");

            _context.Messages.Remove(message);
            _context.SaveChanges();

            return RedirectToAction("MessageList");
        }
    }

    public class MarkAsReadDto
    {
        public int Id { get; set; }
    }
}
