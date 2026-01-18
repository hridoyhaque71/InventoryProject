using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using inventoryProject.Models;
using inventoryProject.ViewModels;

namespace inventoryProject.Controllers
{
    public class ProductsController : Controller
    {
        private StockManageEntities db = new StockManageEntities();

        // GET: products
        public ActionResult Index()
        {
            var products = from p in db.products
                           join s in db.stocks on p.product_id equals s.product_id
                           select new VmProduct
                           {
                               product_id = p.product_id,
                               buying_price = p.buying_price,
                               photo = p.photo,
                               product_name = p.product_name,
                               product_type_id = p.product_type_id,
                               produc_type = p.produc_type,
                               selling_price = p.selling_price,
                               quantity = s.quantity
                           };

            return View(products.ToList());
        }

        // GET: products/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            product product = db.products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // GET: products/Create
        public ActionResult Create()
        {
            ViewBag.product_type_id = new SelectList(db.produc_type, "product_type_id", "product_type_name");
            return View();
        }

        // POST: products/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(product product, HttpPostedFileBase photoFile)
        {
            if (ModelState.IsValid)
            {
                // Image Upload
                if (photoFile != null && photoFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(photoFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    photoFile.SaveAs(path);
                    product.photo = fileName;
                }

                db.products.Add(product);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.product_type_id = new SelectList(db.produc_type, "product_type_id", "product_type_name", product.product_type_id);
            return View(product);
        }

        // GET: products/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            product product = db.products.Find(id);
            if (product == null)
                return HttpNotFound();

            ViewBag.product_type_id = new SelectList(db.produc_type, "product_type_id", "product_type_name", product.product_type_id);
            return View(product);
        }

        // POST: products/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(product product, HttpPostedFileBase photoFile)
        {
            if (ModelState.IsValid)
            {
                // Image Upload (Update if new file uploaded)
                if (photoFile != null && photoFile.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(photoFile.FileName);
                    string path = Path.Combine(Server.MapPath("~/Uploads"), fileName);
                    photoFile.SaveAs(path);
                    product.photo = fileName;
                }

                db.Entry(product).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.product_type_id = new SelectList(db.produc_type, "product_type_id", "product_type_name", product.product_type_id);
            return View(product);
        }

        // GET: products/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            product product = db.products.Find(id);
            if (product == null)
                return HttpNotFound();

            return View(product);
        }

        // POST: products/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            product product = db.products.Find(id);

            // Delete image file from server
            if (!string.IsNullOrEmpty(product.photo))
            {
                string path = Path.Combine(Server.MapPath("~/Uploads"), product.photo);
                if (System.IO.File.Exists(path))
                {
                    System.IO.File.Delete(path);
                }
            }

            db.products.Remove(product);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // GET: API method to get stock and price by product ID
        [HttpGet]
        public JsonResult GetStockByProductId(int id)
        {
            try
            {
                // Find product
                var product = db.products.Find(id);
                if (product == null)
                {
                    return Json(new
                    {
                        success = false,
                        qty = 0,
                        salePrice = 0,
                        message = "Product not found"
                    }, JsonRequestBehavior.AllowGet);
                }

                // Find stock
                var stock = db.stocks.FirstOrDefault(s => s.product_id == id);
                int quantity = stock != null ? (stock.quantity ?? 0) : 0;
                decimal sellingPrice = product.selling_price ?? 0;

                return Json(new
                {
                    success = true,
                    qty = quantity,
                    salePrice = sellingPrice,
                    message = "Success"
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    qty = 0,
                    salePrice = 0,
                    message = ex.Message,
                    error = ex.ToString()
                }, JsonRequestBehavior.AllowGet);
            }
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