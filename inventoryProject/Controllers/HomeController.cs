using System;
using System.Linq;
using System.Web.Mvc;
using inventoryProject.Models;

namespace inventoryProject.Controllers
{
    public class HomeController : Controller
    {
        private StockManageEntities db = new StockManageEntities();

        public ActionResult Index()
        {
            // Get statistics for dashboard
            ViewBag.TotalProducts = db.products.Count();
            ViewBag.TotalSales = db.Sales.Count();
            ViewBag.TotalCustomers = db.customers.Count();
            ViewBag.TotalPurchases = db.purchases.Count();

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}