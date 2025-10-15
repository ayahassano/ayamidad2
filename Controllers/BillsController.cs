using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment1.Controllers
{
    public class BillsController : Controller
    {
        private readonly IUSRContext _context;

        public BillsController(IUSRContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var bills = _context.Bills.ToList();
            return View(bills);
        }

        public IActionResult Details(int id)
        {
            var bill = _context.Bills.FirstOrDefault(b => b.Id == id);
            if (bill == null) return NotFound();
            return View(bill);
        }

        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CustomerId,TotalAmount,DueDate,Status")] Bill bill)
        {
            if (ModelState.IsValid)
            {
                _context.Add(bill);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", bill.CustomerId);
            return View(bill);
        }


        public IActionResult Edit(int id)
        {
            var bill = _context.Bills.Find(id);
            if (bill == null) return NotFound();
            return View(bill);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Bill bill)
        {
            if (ModelState.IsValid)
            {
                _context.Bills.Update(bill);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(bill);
        }

        public IActionResult Delete(int id)
        {
            var bill = _context.Bills.Find(id);
            if (bill == null) return NotFound();
            return View(bill);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var bill = _context.Bills.Find(id);
            if (bill != null)
            {
                _context.Bills.Remove(bill);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
