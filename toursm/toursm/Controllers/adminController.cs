using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using toursm.Models;

namespace toursm.Controllers
{
    public class adminController : Controller
    {
        toursmEntities db = new toursmEntities();

        // GET: admin
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult bookList()
        {
            return View(db.bookings.ToList());
        }
      
        public ActionResult addtrip()
        {
            return View();
        }
        public ActionResult tripList()
        {
            return View(db.Trips.ToList());
        }
        public ActionResult guidList()
        {
            return View(db.guids.ToList());
        }
        public ActionResult Deletetrip(int tripid)
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                Trip m = dbmodel.Trips.Where(x => x.Id == tripid).FirstOrDefault();
                dbmodel.Trips.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("tripList");
            }
        }
        public ActionResult Deleteguid(int idguid)
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                guid m = dbmodel.guids.Where(x => x.Id == idguid).FirstOrDefault();
                dbmodel.guids.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("guidList");
            }
        }
        public ActionResult Deletebook(int idbook)
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                booking m = dbmodel.bookings.Where(x => x.Id == idbook).FirstOrDefault();
                dbmodel.bookings.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("bookList");
            }

        }
        public ActionResult userlist()
        {
            return View(db.customers.ToList());
        }
        [HttpPost]
        public ActionResult addtrip(Trip trip, HttpPostedFileBase imgfile)
        {
            string img = uploadimgfile(imgfile);
            Trip b = new Trip();
            b.tripplace = trip.tripplace;
            b.travelmethod = trip.travelmethod;
            b.traveldes = trip.traveldes;
            b.hotel = trip.hotel;
            b.travelmethod = trip.travelmethod;
            b.time = trip.time;
            b.godate = trip.godate;
            //b.childprice = trip.childprice;
            //b.adultchild = trip.adultchild;
            b.image = img;
            //b.availableadultno = trip.availableadultno;
            //b.availablekideno = trip.availablekideno;

            b.comingdate = trip.comingdate;
            b.city = trip.city;
            db.Trips.Add(b);
            db.SaveChanges();
            return RedirectToAction("addtrip");
        }
        public ActionResult addguids()
        {
            return View();
        }
        [HttpPost]
        public ActionResult addguide(guid guids, HttpPostedFileBase imgfile)
        {
            guid b = new guid();
            b.name = guids.name;
            b.language = guids.language;
            b.image = uploadimgfile(imgfile);
            db.guids.Add(b);
            db.SaveChanges();
            return RedirectToAction("addguids");
        }
        public string uploadimgfile(HttpPostedFileBase file)
        {
            Random r = new Random();
            string path = "-1";
            int random = r.Next();

            string extension = Path.GetExtension(file.FileName);


            path = Path.Combine(Server.MapPath("~/img"), random + Path.GetFileName(file.FileName));
            file.SaveAs(path);
            path = "~/img/" + random + Path.GetFileName(file.FileName);

            return path;
        }
    }
}