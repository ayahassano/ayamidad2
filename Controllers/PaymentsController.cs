using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment1.Controllers
{
    public class PaymentsController : Controller
    {
        
            private readonly IUSRContext _context;

            public PaymentsController(IUSRContext context)
            {
                _context = context;
            }

            public IActionResult Index()
            {
                return View(_context.Payments.ToList());
            }

            public IActionResult Details(int id)
            {
                var payment = _context.Payments.Find(id);
                if (payment == null) return NotFound();
                return View(payment);
            }

        // GET: Payments/Create
        public IActionResult Create()
        {
            ViewData["BillId"] = new SelectList(_context.Bills, "Id", "Id"); // ممكن نعرض رقم الفاتورة
            return View();
        }

        // POST: Payments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,BillId,Amount,PaymentDate")] Payment payment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(payment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BillId"] = new SelectList(_context.Bills, "Id", "Id", payment.BillId);
            return View(payment);
        }

        public IActionResult Edit(int id)
            {
                var payment = _context.Payments.Find(id);
                if (payment == null) return NotFound();
                return View(payment);
            }

            [HttpPost, ValidateAntiForgeryToken]
            public IActionResult Edit(Payment payment)
            {
                if (ModelState.IsValid)
                {
                    _context.Payments.Update(payment);
                    _context.SaveChanges();
                    return RedirectToAction(nameof(Index));
                }
                return View(payment);
            }

            public IActionResult Delete(int id)
            {
                var payment = _context.Payments.Find(id);
                if (payment == null) return NotFound();
                return View(payment);
            }

            [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
            public IActionResult DeleteConfirmed(int id)
            {
                var payment = _context.Payments.Find(id);
                if (payment != null)
                {
                    _context.Payments.Remove(payment);
                    _context.SaveChanges();
                }
                return RedirectToAction(nameof(Index));
            }
        }
    
}