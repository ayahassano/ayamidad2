using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment1.Controllers
{
    public class TicketsController : Controller
    {
        private readonly IUSRContext _context;

        public TicketsController(IUSRContext context)
        {
            _context = context;
        }

        // ✅ عرض جميع التذاكر
        public IActionResult Index()
        {
            return View(_context.Tickets.ToList());
        }

        // ✅ تفاصيل تذكرة
        public IActionResult Details(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        // ✅ إنشاء تذكرة (GET)
        // GET: Tickets/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            return View();
        }

        // POST: Tickets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Issue,Status,CreatedAt,CustomerId")] Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                _context.Add(ticket);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", ticket.CustomerId);
            return View(ticket);
        }


        // ✅ تعديل تذكرة (GET)
        public IActionResult Edit(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        // ✅ تعديل تذكرة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Ticket ticket)
        {
            if (ModelState.IsValid)
            {
                _context.Tickets.Update(ticket);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(ticket);
        }

        // ✅ حذف تذكرة (GET)
        public IActionResult Delete(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket == null) return NotFound();
            return View(ticket);
        }

        // ✅ حذف تذكرة (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ticket = _context.Tickets.Find(id);
            if (ticket != null)
            {
                _context.Tickets.Remove(ticket);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}