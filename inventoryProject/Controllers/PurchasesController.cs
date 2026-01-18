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
    public class PurchasesController : Controller
    {
        private StockManageEntities db = new StockManageEntities();

        // GET: purchases
        public ActionResult Index()
        {
            var purchases = db.purchases.Include(p => p.product).Include(p => p.store).Include(p => p.supplier);
            return View(purchases.ToList());
        }

        // GET: purchases/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            purchase purchase = db.purchases.Find(id);
            if (purchase == null)
            {
                return HttpNotFound();
            }
            return View(purchase);
        }

        // GET: purchases/Create
        public ActionResult Create()
        {
            ViewBag.product_id = new SelectList(db.products, "product_id", "product_name");
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name");
            ViewBag.supplier_id = new SelectList(db.suppliers, "supplier_id", "supplier_name");
            return View();
        }

        // POST: purchases/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "purchase_id,product_id,supplier_id,store_id,purchase_date,unit_price,quantity,total_price,vat,grand_total_price,stock_status,memo_no,coomments")] purchase purchase)
        {
            if (ModelState.IsValid)
            {
                db.purchases.Add(purchase);

                // update stock
                var oStock = db.stocks.FirstOrDefault(o => o.product_id == purchase.product_id);
                if (oStock == null)
                {
                    oStock = new stock
                    {
                        product_id = purchase.product_id,
                        store_id = purchase.store_id,
                        quantity = purchase.quantity,
                        status = "in"
                    };
                    db.stocks.Add(oStock);
                }
                else
                {
                    oStock.quantity += purchase.quantity;
                    oStock.status = "in";
                }

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.product_id = new SelectList(db.products, "product_id", "product_name", purchase.product_id.HasValue ? purchase.product_id.Value.ToString() : "");
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", purchase.store_id.HasValue ? purchase.store_id.Value.ToString() : "");
            ViewBag.supplier_id = new SelectList(db.suppliers, "supplier_id", "supplier_name", purchase.supplier_id.HasValue ? purchase.supplier_id.Value.ToString() : "");
            return View(purchase);
        }

        // GET: purchases/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            purchase purchase = db.purchases.Find(id);
            if (purchase == null)
                return HttpNotFound();

            ViewBag.product_id = new SelectList(db.products, "product_id", "product_name", purchase.product_id.HasValue ? purchase.product_id.Value.ToString() : "");
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", purchase.store_id.HasValue ? purchase.store_id.Value.ToString() : "");
            ViewBag.supplier_id = new SelectList(db.suppliers, "supplier_id", "supplier_name", purchase.supplier_id.HasValue ? purchase.supplier_id.Value.ToString() : "");
            return View(purchase);
        }

        // POST: purchases/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "purchase_id,product_id,supplier_id,store_id,purchase_date,unit_price,quantity,total_price,vat,grand_total_price,stock_status,memo_no,coomments")] purchase purchase)
        {
            if (ModelState.IsValid)
            {
                db.Entry(purchase).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.product_id = new SelectList(db.products, "product_id", "product_name", purchase.product_id.HasValue ? purchase.product_id.Value.ToString() : "");
            ViewBag.store_id = new SelectList(db.stores, "store_id", "store_name", purchase.store_id.HasValue ? purchase.store_id.Value.ToString() : "");
            ViewBag.supplier_id = new SelectList(db.suppliers, "supplier_id", "supplier_name", purchase.supplier_id.HasValue ? purchase.supplier_id.Value.ToString() : "");
            return View(purchase);
        }

        // GET: purchases/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            purchase purchase = db.purchases.Find(id);
            if (purchase == null)
                return HttpNotFound();

            return View(purchase);
        }

        // POST: purchases/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            purchase purchase = db.purchases.Find(id);

            // update stock
            var oStock = db.stocks.FirstOrDefault(o => o.product_id == purchase.product_id);
            if (oStock != null)
            {
                oStock.quantity -= purchase.quantity;
                oStock.status = "out";
            }

            db.purchases.Remove(purchase);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
