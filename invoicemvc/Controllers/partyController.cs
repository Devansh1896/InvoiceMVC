using invoicemvc.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Dynamic;

namespace invoicemvc.Controllers
{
    public class partyController : Controller
    {
        private demoEntities db = new demoEntities();

        // GET: parties
        public ActionResult Index()
        {
           
            dynamic mymodel = new ExpandoObject();
            mymodel.partylist = db.parties.ToList();
            mymodel.productlist = db.products.ToList();

            return View(mymodel);
        }

        // GET: parties/Details/5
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

        // GET: parties/Create
        public ActionResult AddParty()
        {
            return View();
        }

        // POST: parties/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddParty([Bind(Include = "partyid,partyname,mobileno,address,email")] party party)
        {
            if (ModelState.IsValid)
            {
                db.parties.Add(party);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(party);
        }

        // GET: parties/Edit/5
        public ActionResult EditParty(long? id)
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

        // POST: parties/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken] 
        public ActionResult EditParty([Bind(Include = "partyid,partyname,mobileno,address,email")] party party)
        {
            if (ModelState.IsValid)
            {
                db.Entry(party).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(party);
        }

        // GET: parties/Delete/5
        public ActionResult DeleteParty(long? id)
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

        // POST: parties/Delete/5
        [HttpPost, ActionName("DeleteParty")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteParty(long id)
        {
            party party = db.parties.Find(id);
            db.parties.Remove(party);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //public ActionResult AssignProduct()
        //{
        //    return View();
        //    //product ap = new product();
        //    //ap = db.products.FirstOrDefault();
        //    //return PartialView("AssignProduct", ap);
        //}

        //public PartialViewResult AssignProduct()
        //{
        //    return PartialView("AssignProduct", new product());
        //}

        //public PartialViewResult AssignParty()
        //{
        //    return PartialView("AssignParty", new party());
        //}

        //public ActionResult AssignProduct()
        //{
        //    dynamic mymodel = new ExpandoObject();
        //    mymodel.product = db.products.ToList();
        //    mymodel.party = db.parties.ToList();

        //    return View(mymodel);
        //}

        public ActionResult MultipleAjax(int[] values, int passid)
        {
            List<mapping> lst = new List<mapping>(); 
                
            var val = values.Length;
            int psid = passid;
            for (var i = 0; i < val; i++)
            {
                var item = values[i];
                mapping mp = new mapping();
                mp.prdid = values[i];
                mp.prtid = psid;
                lst.Add(mp);
            }
            using (var mpdata = new demoEntities())
            {
                mpdata.mappings.AddRange(lst);
                mpdata.SaveChanges();
            }

            return RedirectToAction("Index");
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
