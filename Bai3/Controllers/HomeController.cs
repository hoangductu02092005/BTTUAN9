using Bai3.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bai3.Controllers
{
    public class HomeController : Controller
    {
        QL_NHANSUEntities2 db = new QL_NHANSUEntities2();
        public ActionResult Index(string search)
        {
            var dsNV = db.EMPLOYEEs.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                dsNV = dsNV.Where(nv =>
                    nv.NAME.Contains(search.ToLower()) ||
                    nv.CITY.Contains(search.ToLower()));
            }
            return View(dsNV.ToList());
        }
        //public ActionResult Index()
        //{
        //    List<EMPLOYEE> dsNV = db.EMPLOYEEs.ToList();
        //    return View(dsNV);
        //}
        public ActionResult _Deparment()
        {
            var deps = db.DEPARMENTs.ToList();
            return PartialView(deps);
        }
        public ActionResult _TheoDeparment(string maDEP)
        {
            var nhanviens = db.EMPLOYEEs
                              .Where(e => e.DEPTID == maDEP)
                              .ToList();

            ViewBag.MaDep = maDEP;

            return View("Index", nhanviens);
        }
        [HttpGet]
        public ActionResult Create()
        {
            ViewBag.GenderList = new SelectList(new[]
            {
                new { Value = "Nam", Text = "Nam" },
                new { Value = "Nữ", Text = "Nữ" },
                new { Value = "Khác", Text = "Khác" }
            }, "Value", "Text");
            ViewBag.DeptList = new SelectList(db.DEPARMENTs.ToList(), "DEPTID", "NAME");
            return View();
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(EMPLOYEE emp, HttpPostedFileBase UploadImage)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        if (UploadImage != null && UploadImage.ContentLength > 0)
        //        {
        //            string fileName = Path.GetFileName(UploadImage.FileName);
        //            string path = Path.Combine(Server.MapPath("~/Images/"), fileName);
        //            UploadImage.SaveAs(path);

        //            emp.HINHANH = "/Images/" + fileName;
        //        }
        //        db.EMPLOYEEs.Add(emp);
        //        db.SaveChanges();
        //        return RedirectToAction("Index");
        //    }

        //    ViewBag.GenderList = new SelectList(new[] 
        //    {
        //        new { Value = "Nam", Text = "Nam" },
        //        new { Value = "Nữ", Text = "Nữ" },
        //    }, "Value", "Text", emp.GENDER);

        //    ViewBag.DeptList = new SelectList(db.DEPARMENTs.ToList(), "DEPTID", "NAME", emp.DEPTID);

        //    return View(emp);
        //}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(EMPLOYEE emp, HttpPostedFileBase UploadImage)
        {
            if (ModelState.IsValid)
            {
                var maxId = db.EMPLOYEEs
                              .OrderByDescending(x => x.ID)
                              .Select(x => x.ID)
                              .FirstOrDefault();

                int next = 1;
                if (!string.IsNullOrEmpty(maxId))
                {
                    int current;
                    if (int.TryParse(maxId, out current))
                        next = current + 1;
                }

                emp.ID = next.ToString();   // → "1", "2", "3", "4", ...

                // 🟢 2️⃣ Xử lý upload ảnh
                if (UploadImage != null && UploadImage.ContentLength > 0)
                {
                    string fileName = Path.GetFileName(UploadImage.FileName);
                    string path = Path.Combine(Server.MapPath("~/Images/"), fileName);
                    UploadImage.SaveAs(path);
                    emp.HINHANH = "/Images/" + fileName;
                }

                // 🟢 3️⃣ Lưu dữ liệu
                db.EMPLOYEEs.Add(emp);
                db.SaveChanges();

                return RedirectToAction("Index");
            }

            // 🔁 Nạp lại dropdown nếu có lỗi
            ViewBag.GenderList = new SelectList(new[]
            {
                new { Value = "Nam", Text = "Nam" },
                new { Value = "Nữ", Text = "Nữ" },
                new { Value = "Khác", Text = "Khác" }
            }, "Value", "Text", emp.GENDER);

            ViewBag.DeptList = new SelectList(db.DEPARMENTs.ToList(), "DEPTID", "NAME", emp.DEPTID);

            return View(emp);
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
        public ActionResult Edit(string id)
        {
            var emp = db.EMPLOYEEs.FirstOrDefault(m => m.ID == id);
            ViewBag.GenderList = new SelectList(new[]
            {
                new { Value = "Nam", Text = "Nam" },
                new { Value = "Nữ", Text = "Nữ" },
            }, "Value", "Text", emp.GENDER);

            ViewBag.DeptList = new SelectList(db.DEPARMENTs.ToList(), "DEPTID", "NAME", emp.DEPTID);

            return View(emp);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(EMPLOYEE emp, HttpPostedFileBase UploadImage)
        {
            if (ModelState.IsValid)
            {
                var existing = db.EMPLOYEEs.Find(emp.ID);
                if (existing != null)
                {
                    existing.NAME = emp.NAME;
                    existing.GENDER = emp.GENDER;
                    existing.CITY = emp.CITY;
                    existing.DEPTID = emp.DEPTID;

                    if (UploadImage != null && UploadImage.ContentLength > 0)
                    {
                        string fileName = Path.GetFileName(UploadImage.FileName);
                        string path = Path.Combine(Server.MapPath("~/Images/"), fileName);
                        UploadImage.SaveAs(path);
                        existing.HINHANH = "~/Images/" + fileName;
                    }

                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(emp);
        }
        public ActionResult Details(string id)
        {
            var dt_emp = db.EMPLOYEEs.Where(x => x.ID == id).First();
            return View(dt_emp);
        }
        public ActionResult Delete(string id)
        {
            var D_emp = db.EMPLOYEEs.First(m => m.ID == id);
            return View(D_emp);
        }
        [HttpPost]
        public ActionResult Delete(string id, FormCollection collection)
        {
            var D_cat = db.EMPLOYEEs.Where(m => m.ID == id).First();
            db.EMPLOYEEs.Remove(D_cat);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}