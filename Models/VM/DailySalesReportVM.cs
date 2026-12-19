using asp_dot_net_core_web_app_mvc_fast_food_system.Models.Base;

namespace asp_dot_net_core_web_app_mvc_fast_food_system.Models.VM
{
    public class DailySalesReportVM
    {
        public DateTime Date { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalSales { get; set; }

        public List<Order> Orders { get; set; }
    }
}
