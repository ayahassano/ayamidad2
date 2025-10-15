using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Controllers
{
    public class SubscriptionsController : Controller
    {
        private readonly IUSRContext _context;

        public SubscriptionsController(IUSRContext context)
        {
            _context = context;
        }

        // GET: Subscriptions
        public async Task<IActionResult> Index()
        {
            var subscriptions = await _context.Subscriptions
                .Include(s => s.Customer)
                .Include(s => s.ServicePlan)
                .ToListAsync();
            return View(subscriptions);
        }

        // GET: Subscriptions/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName");
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "PlanName");
            return View();
        }

        // POST: Subscriptions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CustomerId,ServicePlanId,StartDate,EndDate,Status")] Subscription subscription)
        {
            if (ModelState.IsValid)
            {
                _context.Add(subscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", subscription.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "PlanName", subscription.ServicePlanId);
            return View(subscription);
        }

        // GET: Subscriptions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription == null) return NotFound();

            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", subscription.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "PlanName", subscription.ServicePlanId);

            return View(subscription);
        }

        // POST: Subscriptions/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,CustomerId,ServicePlanId,StartDate,EndDate,Status")] Subscription subscription)
        {
            if (id != subscription.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(subscription);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["CustomerId"] = new SelectList(_context.Customers, "Id", "FullName", subscription.CustomerId);
            ViewData["ServicePlanId"] = new SelectList(_context.ServicePlans, "Id", "PlanName", subscription.ServicePlanId);

            return View(subscription);
        }
    }
}