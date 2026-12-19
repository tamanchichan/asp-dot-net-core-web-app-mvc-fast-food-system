using asp_dot_net_core_web_app_mvc_fast_food_system.Areas.Identity.Data;
using asp_dot_net_core_web_app_mvc_fast_food_system.Models.Base;
using asp_dot_net_core_web_app_mvc_fast_food_system.Models.VM;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace asp_dot_net_core_web_app_mvc_fast_food_system.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ILogger<ReportsController> _logger;

        private readonly UserManager<SystemUser> _userManager;

        private readonly SignInManager<SystemUser> _signInManager;

        private readonly FastFoodSystemDbContext _context;

        public ReportsController(ILogger<ReportsController> logger, UserManager<SystemUser> userManager, SignInManager<SystemUser> signInManager, FastFoodSystemDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        public IActionResult Index()
        {
            List<DailySalesReportVM> orderReports = _context.Orders
                .Include(o => o.OrderProducts)
                .Where(order => order.IsCanceled == false)
                .ToList()
                .GroupBy(order => order.ReadyTime.Date)
                .Select(group => new DailySalesReportVM
                {
                    Date = group.Key,
                    TotalOrders = group.Count(),
                    TotalSales = group.Sum(order => order.TotalPrice),
                    Orders = group.ToList()
                })
                .OrderByDescending(r => r.Date)
                .ToList();

            return View(orderReports);
        }

        public IActionResult Orders(DateTime date)
        {
            List<Order> orders = _context.Orders
                .Include(o => o.OrderProducts)
                    .ThenInclude(op => op.Product)
                .Where(order => order.IsCanceled == false && order.ReadyTime.Date == date.Date)
                .ToList();

            return View(orders);
        }
    }
}
