using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Assignment1.Controllers
{
    public class HardwaresController : Controller
    {
        private readonly IUSRContext _context;

        public HardwaresController(IUSRContext context)
        {
            _context = context;
        }

        // ✅ عرض جميع الأجهزة
        public IActionResult Index()
        {
            return View(_context.Hardwares.ToList());
        }

        // ✅ تفاصيل جهاز
        public IActionResult Details(int id)
        {
            var hw = _context.Hardwares.Find(id);
            if (hw == null) return NotFound();
            return View(hw);
        }

        // ✅ إنشاء جهاز (GET)
        // GET: Hardwares/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            return View();
        }

        // POST: Hardwares/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SerialNumber,DeliveryDate,CustomerId")] Hardware hardware)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hardware);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", hardware.CustomerId);
            return View(hardware);
        }


        // ✅ تعديل جهاز (GET)
        public IActionResult Edit(int id)
        {
            var hw = _context.Hardwares.Find(id);
            if (hw == null) return NotFound();
            return View(hw);
        }

        // ✅ تعديل جهاز (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Hardware hardware)
        {
            if (ModelState.IsValid)
            {
                _context.Hardwares.Update(hardware);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(hardware);
        }

        // ✅ حذف جهاز (GET)
        public IActionResult Delete(int id)
        {
            var hw = _context.Hardwares.Find(id);
            if (hw == null) return NotFound();
            return View(hw);
        }

        // ✅ حذف جهاز (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var hw = _context.Hardwares.Find(id);
            if (hw != null)
            {
                _context.Hardwares.Remove(hw);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
