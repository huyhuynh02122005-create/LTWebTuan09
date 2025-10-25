using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QL_NhanSuN.Models;

namespace QL_NhanSuN.Controllers
{
    public class HomeController : Controller
    {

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
        public ActionResult Index()
        {
            Model1 data = new Model1();
            List<tbl_Employee> ds = data.tbl_Employees.ToList();
            return View(ds);
        }
        public ActionResult ThemMoi()
        {
            return View();
        }
        [HttpPost]
        public ActionResult ThemMoi(tbl_Employee e)
        {
            Model1 data = new Model1();
            data.tbl_Employees.Add(e);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Edit(int id)
        {
            Model1 data = new Model1();
            var EB_tin = data.tbl_Employees.First(m => m.Id == id);
            return View(EB_tin);
        }
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            Model1 data = new Model1();
            var Ltin = data.tbl_Employees.First(m => m.Id == id);
            var E_Loaitin = collection["Tentheloai"];
            Ltin.Id = id;
            Ltin.Name = E_Loaitin;
            UpdateModel(Ltin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult Details(int id)
        {
            Model1 data = new Model1();
            var Details_tin = data.tbl_Employees.Where(m => m.Id == id).First();
            return View(Details_tin);
        }
        public ActionResult Delete(int id)
        {
            Model1 data = new Model1();
            var D_tin = data.tbl_Employees.Where(m => m.Id == id).First();
            return View(D_tin);
        }
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            Model1 data = new Model1();
            var D_tin = data.tbl_Employees.Where(m => m.Id == id).First();
            data.tbl_Employees.Remove(D_tin);
            data.SaveChanges();
            return RedirectToAction("Index");
        }
        public ActionResult DanhSachNVPB()
        {
            using (Model1 data = new Model1())
            { 
                var list = data.tbl_Employees.Include("tbl_Deparment").ToList();
                return View(list);
            }
        }
        public ActionResult DanhSachPB()
        {
            using (Model1 data = new Model1())
            {
                List<tbl_Deparment> ds = data.tbl_Deparments.ToList();
                return View(ds);
            }
        }
        public ActionResult NhanSuTheoPB(int? id)
        {
            using (Model1 data = new Model1())
            {
                List<tbl_Employee> dsNhanSu = data.tbl_Employees
                                                  .Where(e => e.Detld == id)
                                                  .ToList();
                return View(dsNhanSu);
            }
        }


    }
}