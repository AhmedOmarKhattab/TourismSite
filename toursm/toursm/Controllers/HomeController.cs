using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using toursm.Models;

namespace toursm.Controllers
{
    public class HomeController : Controller
    {
        toursmEntities db = new toursmEntities();
        public ActionResult Index(string email="")
        {
            //if (DateTime.Now.Month <8 &&DateTime.Now.Year==2024)
            //{
               allproject ad = new allproject();
                if (email != "")
                {
                    var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                    ad.email = cus.email;
                    ad.name = cus.name;
                }
                ad.triplists = db.Trips.Select(s => new triplist
                {
                    tripplace = s.tripplace,
                    godate = s.godate,
                    comingdate = s.comingdate,
                    Id = s.Id,
                    image = s.image

                }).ToList();


                return View(ad);
            //}
            //else
            //{
            //    return View();

            //}

        }
        public ActionResult alltrips(string email = "",string triptype="")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            if (triptype == "")
            {
                ad.triplists = db.Trips.Select(s => new triplist
                {
                    tripplace = s.tripplace,
                    godate = s.godate,
                    comingdate = s.comingdate,
                    Id = s.Id,
                    city=s.city,
                    image = s.image

                }).ToList();
            }
            else
            {
                ad.triplists = db.Trips.Where(x=>x.type==triptype).Select(s => new triplist
                {
                    tripplace = s.tripplace,
                    godate = s.godate,
                    comingdate = s.comingdate,
                    Id = s.Id,
                    city = s.city,

                    image = s.image

                }).ToList();
            }
          


            return View(ad);
        }
        public ActionResult login()
        {

            return View();
        }

        public ActionResult deletebooking(int bookid,string email="")
        {
            using (toursmEntities dbmodel = new toursmEntities())
            {
                booking m = dbmodel.bookings.Where(x => x.Id == bookid).FirstOrDefault();
                dbmodel.bookings.Remove(m);
                dbmodel.SaveChanges();
                return RedirectToAction("bookingList",new { email=email});
            }

        }
       
        [HttpPost]
        public ActionResult login(customer h)
        {
            try
            {

                customer userloginin = db.customers.Where(x => x.email == h.email && x.password == h.password).SingleOrDefault();
                if (userloginin != null)
                {

                    Session["ad_id"] = h.email.ToString();
                    return RedirectToAction("Index", new { email = Session["ad_id"] });

                }
                else
                {
                    ViewBag.error = "Invalid username or password";
                    return RedirectToAction("login");


                }
            }
            catch
            {
                Response.Write("<script>alert('خطأ فى كلمة المرور'); </script>");
                return RedirectToAction("login");
            }

        }
        public ActionResult signup()
        {

            return View();
        }
        [HttpPost]
        public ActionResult signup(customer n)
        {
            try
            {
                customer m = new customer();
                m.email = n.email;
                m.name = n.name;
                m.adress = n.adress;
                m.password = n.password;
                m.phone = n.phone;
                db.customers.Add(m);
                db.SaveChanges();
                return RedirectToAction("login");
            }
            catch
            {
                return View();

            }

        }
        public ActionResult Guids(string email="")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            ad.guidLists = db.guids.Select(s => new guidList
            {
                name = s.name,
                image = s.image,
                language = s.language,
                Id = s.Id

            }).ToList();


            return View(ad);
        }
        public ActionResult Service(string email="")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            return View(ad);
        }
      
        public ActionResult tripdetials(int tripid,string mess="",string email="")
        {
            allproject b = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                b.email = cus.email;
                b.name = cus.name;
            }
            var v = db.Trips.Where(x => x.Id == tripid).SingleOrDefault();
            b.Id = v.Id;
            b.tripplace = v.tripplace;
            b.godate = v.godate;
            //b.availableadultno = v.availableadultno;
            //b.availablekideno = v.availablekideno;
            b.comingdate = v.comingdate;
            b.travelmethod = v.travelmethod;
            b.traveldes = v.traveldes;
            //b.childprice = v.childprice;
            //b.adultchild = v.adultchild;
            b.hotel = v.hotel;
            b.image = v.image;
            b.city = v.city;
            b.tiketprice = v.tiketprice;
            b.time = v.time;

            //b.mess = mess;
            return View(b);
        }
        public ActionResult booking(int tripid, string mess = "", string email = "")
        {
            allproject b = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                b.email = cus.email;
                b.name = cus.name;
            }
            var v = db.Trips.Where(x => x.Id == tripid).SingleOrDefault();
            b.Id = v.Id;
            b.tripplace = v.tripplace;
            b.godate = v.godate;
            b.comingdate = v.comingdate;
            b.travelmethod = v.travelmethod;
            b.traveldes = v.traveldes;
            b.hotel = v.hotel;
            b.image = v.image;
            b.city = v.city;
            b.tiketprice = v.tiketprice;

            return View(b);
        }
        [HttpPost]
        public ActionResult addbook(bookModel bookModel)
        {
            booking b = new booking();
            b.name = bookModel.name; 
            b.phone = bookModel.phone;
            b.idcard = bookModel.idcard;
            b.tripid = bookModel.Id;
            b.date = DateTime.Now;
            b.travelerNo = bookModel.travelerNo;
           if(db.customers.Where(x=>x.email==bookModel.email).SingleOrDefault()==null)
            {
                return RedirectToAction("booking", new { mess="الايميل الذى ادخلته غير صحيح", tripid = bookModel.Id,email=bookModel.email });

            }
            else
            {
                b.email = bookModel.email;
                db.bookings.Add(b);
                db.SaveChanges();
                return RedirectToAction("bookingList", new { mess = "تم الحجز بنجاح",email = bookModel.email }); ;

            }
           
        }
        public ActionResult bookingList(string email = "")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
            ad.booklists = db.bookings.Where(x=>x.email==email).Select(s => new booklist
            {
                name = s.name,
                //adultage = s.adultage,
                //kideage = s.kideage,
                idcard=s.idcard,
                tripid=s.tripid,
                phone=s.phone,
                Id = s.Id,
                travelNo=s.travelerNo

            }).ToList();
            return View(ad);
        }
        public ActionResult opin(string email = "")
        {
            allproject ad = new allproject();
            if (email != "")
            {
                var cus = db.customers.Where(x => x.email == email).SingleOrDefault();
                ad.email = cus.email;
                ad.name = cus.name;
            }
           
            return View(ad);
        }
        [HttpPost]
        public ActionResult addopin(allproject allproject)
        {
            opin n = new opin();
            n.name = allproject.name;
            n.opin1 = allproject.opin1;
            db.opins.Add(n);
            db.SaveChanges();
            return RedirectToAction("opinList", new { email=allproject.email });

        }
        public ActionResult opinList(string email = "")
        {
            allproject n = new allproject();
            n.opins = db.opins.ToList();
            return View(n);
        }

    }
}