using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using inventoryProject.Models;

namespace inventoryProject.Controllers
{
    public class SalesController : Controller
    {
        private StockManageEntities db = new StockManageEntities();

        // GET: Sales
        public ActionResult Index()
        {
            var sales = db.Sales.Include(s => s.customer).Include(s => s.store).Include(s => s.product);
            return View(sales.ToList());
        }

        // GET: Sales/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sale sale = db.Sales.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }
            return View(sale);
        }

        // GET: Sales/Create
        public ActionResult Create()
        {
            ViewBag.product_id = new SelectList(db.products.OrderBy(p => p.product_name), "product_id", "product_name");
            ViewBag.customer_id = new SelectList(db.customers.OrderBy(c => c.customer_name), "customer_id", "customer_name");
            ViewBag.store_id = new SelectList(db.stores.OrderBy(s => s.store_name), "store_id", "store_name");

            return View(new Sale());
        }

        // POST: Sales/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "sale_id,product_id,customer_id,store_id,sale_date,rate,quantity,total_price,vat,discount,net_total_price,stock_status,memo_no,coomments")] Sale sale)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Check if stock is available
                    var oStock = db.stocks.FirstOrDefault(o => o.product_id == sale.product_id);
                    if (oStock == null)
                    {
                        ModelState.AddModelError("", "Stock not found for this product.");
                        LoadViewBagData(sale);
                        return View(sale);
                    }

                    int currentStock = oStock.quantity ?? 0;
                    int saleQty = sale.quantity ?? 0;

                    if (currentStock < saleQty)
                    {
                        ModelState.AddModelError("", $"Insufficient stock! Only {currentStock} units available.");
                        LoadViewBagData(sale);
                        return View(sale);
                    }

                    // Add sale
                    db.Sales.Add(sale);

                    // Update stock
                    oStock.quantity = currentStock - saleQty;
                    oStock.status = "out";

                    // Save changes
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Sale created successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error creating sale: " + ex.Message);
                }
            }

            LoadViewBagData(sale);
            return View(sale);
        }

        // GET: Sales/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sale sale = db.Sales.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }

            LoadViewBagData(sale);
            return View(sale);
        }

        // POST: Sales/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "sale_id,product_id,customer_id,store_id,sale_date,rate,quantity,total_price,vat,discount,net_total_price,stock_status,memo_no,coomments")] Sale sale)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Get original sale
                    var originalSale = db.Sales.AsNoTracking().FirstOrDefault(s => s.sale_id == sale.sale_id);
                    if (originalSale == null)
                    {
                        return HttpNotFound();
                    }

                    // Get stock
                    var oStock = db.stocks.FirstOrDefault(o => o.product_id == sale.product_id);
                    if (oStock == null)
                    {
                        ModelState.AddModelError("", "Stock not found for this product.");
                        LoadViewBagData(sale);
                        return View(sale);
                    }

                    // Restore original quantity to stock
                    oStock.quantity += originalSale.quantity;

                    // Check if new quantity is available
                    if (oStock.quantity < sale.quantity)
                    {
                        ModelState.AddModelError("", $"Insufficient stock! Only {oStock.quantity} units available.");
                        LoadViewBagData(sale);
                        return View(sale);
                    }

                    // Deduct new quantity from stock
                    oStock.quantity -= sale.quantity;
                    oStock.status = "out";

                    // Update sale
                    db.Entry(sale).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Sale updated successfully!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error updating sale: " + ex.Message);
                }
            }

            LoadViewBagData(sale);
            return View(sale);
        }

        // GET: Sales/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Sale sale = db.Sales.Find(id);
            if (sale == null)
            {
                return HttpNotFound();
            }
            return View(sale);
        }

        // POST: Sales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                Sale sale = db.Sales.Find(id);
                if (sale == null)
                {
                    return HttpNotFound();
                }

                // Restore stock
                var oStock = db.stocks.FirstOrDefault(o => o.product_id == sale.product_id);
                if (oStock != null)
                {
                    oStock.quantity += sale.quantity;
                    oStock.status = "in";
                }

                // Delete sale
                db.Sales.Remove(sale);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Sale deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error deleting sale: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // Helper method to load ViewBag data
        private void LoadViewBagData(Sale sale = null)
        {
            ViewBag.product_id = new SelectList(db.products.OrderBy(p => p.product_name), "product_id", "product_name", sale?.product_id);
            ViewBag.customer_id = new SelectList(db.customers.OrderBy(c => c.customer_name), "customer_id", "customer_name", sale?.customer_id);
            ViewBag.store_id = new SelectList(db.stores.OrderBy(s => s.store_name), "store_id", "store_name", sale?.store_id);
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