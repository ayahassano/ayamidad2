using Assignment1.Data;
using Assignment1.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Assignment1.Controllers
{
    public class HomeController : Controller
    {
        private readonly IUSRContext _context;

        public HomeController(IUSRContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var stats = new
            {
                CustomersCount = _context.Customers.Count(),
                ActiveSubscriptions = _context.Subscriptions.Count(s => s.Status == "Active"),
                InactiveSubscriptions = _context.Subscriptions.Count(s => s.Status != "Active"),
                BillsCount = _context.Bills.Count(),
                UnpaidBills = _context.Bills.Count(b => b.Status == "غير مدفوعة"),
                PaidBills = _context.Bills.Count(b => b.Status == "مدفوعة"),
                TicketsOpen = _context.Tickets.Count(t => t.Status == "مفتوحة"),
                TicketsClosed = _context.Tickets.Count(t => t.Status == "مغلقة"),
                HardwaresCount = _context.Hardwares.Count(),
                ServicePlansCount = _context.ServicePlans.Count()
            };

            return View(stats);
        }
    }
}
