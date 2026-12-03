using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using invoicemvc.Models;

namespace invoicemvc.Controllers
{
    public class InvoiceController : Controller
    {
        private demoEntities db = new demoEntities();

        // GET: Invoice
        public ActionResult Index()
        {
            return View(db.parties.ToList());
        }

        // GET: Invoice/Details/5
        public ActionResult Details(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            party party = db.parties.Find(id);
            if (party == null)
            {
                return HttpNotFound();
            }
            return View(party);
        }

        // GET: Invoice/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Invoice/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "partyid,partyname,mobileno,address,email")] party party)
        {
            if (ModelState.IsValid)
            {
                db.parties.Add(party);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(party);
        }

        // GET: Invoice/Edit/5
        public ActionResult Edit(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            party party = db.parties.Find(id);
            if (party == null)
            {
                return HttpNotFound();
            }
            return View(party);
        }

        // POST: Invoice/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "partyid,partyname,mobileno,address,email")] party party)
        {
            if (ModelState.IsValid)
            {
                db.Entry(party).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(party);
        }

        // GET: Invoice/Delete/5
        public ActionResult Delete(long? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            party party = db.parties.Find(id);
            if (party == null)
            {
                return HttpNotFound();
            }
            return View(party);
        }

        // POST: Invoice/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(long id)
        {
            party party = db.parties.Find(id);
            db.parties.Remove(party);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult GenerateInvoice(int partyid)
        {

            //List<int> obj = db.mappings.Where(partyid);
            var mpdata = new demoEntities();
            var assignedproduct = from ap in mpdata.mappings
                                  where ap.prtid == partyid 
                                  select ap;


            var assignedp = from pname in mpdata.products
                            join mp in mpdata.mappings on pname.productid equals mp.prdid
                            where mp.prtid == partyid
                            select pname;
            

            return PartialView("_GenerateInvoice", assignedp);



        }

        public ActionResult AddInvoice([Bind(Include = "invoiceid,invoiceamount")] invoice invoice)
        {
            if (ModelState.IsValid)
            {
                db.invoices.Add(invoice);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

           return View(invoice);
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

//foreach (mapping std in assignedproduct)
//{
//    Console.WriteLine(std.prdid);
//   assignedp = (List<product>)(from pname in mpdata.products
//                where pname.productid == std.prdid
//                select pname);

//}

//ViewBag.data = assignedp;
