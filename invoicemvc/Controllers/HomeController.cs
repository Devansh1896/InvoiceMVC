using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Web;  
using System.Web.Mvc;  
using invoicemvc.Models;  
  
namespace Registration.Controllers {  
    public class HomeController: Controller {  
  
        public ActionResult Index() {  
            return View();  
        }  
  
        //[HttpPost]  
        //public ActionResult Index(party obj)  
  
        //{  
        //    if (ModelState.IsValid) {
        //        demoEntities db = new demoEntities();  
        //        db.parties.Add(obj);  
        //        db.SaveChanges();  
        //    }  
        //    return View(obj);  
        //}  
    }  
}  