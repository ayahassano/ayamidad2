using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Assignment1.Controllers
{
    public class ServicePlansController : Controller
    {
        private readonly IUSRContext _context;

        public ServicePlansController(IUSRContext context)
        {
            _context = context;
        }

        // ✅ عرض كل الخطط
        public IActionResult Index()
        {
            return View(_context.ServicePlans.ToList());
        }

        // ✅ تفاصيل خطة
        public IActionResult Details(int id)
        {
            var plan = _context.ServicePlans.Find(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        // ✅ إنشاء خطة (GET)
        public IActionResult Create()
        {
            return View();
        }

        // ✅ إنشاء خطة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(ServicePlan plan)
        {
            if (ModelState.IsValid)
            {
                _context.ServicePlans.Add(plan);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        // ✅ تعديل خطة (GET)
        public IActionResult Edit(int id)
        {
            var plan = _context.ServicePlans.Find(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        // ✅ تعديل خطة (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(ServicePlan plan)
        {
            if (ModelState.IsValid)
            {
                _context.ServicePlans.Update(plan);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        }

        // ✅ حذف خطة (GET)
        public IActionResult Delete(int id)
        {
            var plan = _context.ServicePlans.Find(id);
            if (plan == null) return NotFound();
            return View(plan);
        }

        // ✅ حذف خطة (POST)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var plan = _context.ServicePlans.Find(id);
            if (plan != null)
            {
                _context.ServicePlans.Remove(plan);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}