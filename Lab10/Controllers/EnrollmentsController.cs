using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using Lab10.Models;

namespace Lab10.Controllers
{
    public class EnrollmentsController : Controller
    {
        private UniversityDBEntities db = new UniversityDBEntities();

        // GET: Enrollments
        public ActionResult Index()
        {
            var enrollments = db.Enrollment
                .Where(e => !e.IsDeleted)
                .Include(e => e.Course)
                .Include(e => e.Student)
                .Where(e => !e.Course.IsDeleted && !e.Student.IsDeleted);
            return View(enrollments.ToList());
        }

        // GET: Enrollments/Deleted
        public ActionResult Deleted()
        {
            var enrollments = db.Enrollment
                .Where(e => e.IsDeleted)
                .Include(e => e.Course)
                .Include(e => e.Student);
            return View(enrollments.ToList());
        }

        // POST: Enrollments/Restore/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Restore(int id)
        {
            Enrollment enrollment = db.Enrollment.Find(id);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            enrollment.IsDeleted = false;
            db.SaveChanges();
            return RedirectToAction("Deleted");
        }

        // GET: Enrollments/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enrollment enrollment = db.Enrollment
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefault(e => e.EnrollmentID == id && !e.IsDeleted);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            return View(enrollment);
        }

        // GET: Enrollments/Create
        public ActionResult Create()
        {
            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title");
            ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName");
            return View();
        }

        // POST: Enrollments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "EnrollmentID,Grade,CourseID,StudentID")] Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                enrollment.IsDeleted = false;
                db.Enrollment.Add(enrollment);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
            ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
            return View(enrollment);
        }

        // GET: Enrollments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enrollment enrollment = db.Enrollment.FirstOrDefault(e => e.EnrollmentID == id && !e.IsDeleted);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
            ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
            return View(enrollment);
        }

        // POST: Enrollments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "EnrollmentID,Grade,CourseID,StudentID")] Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(enrollment).State = EntityState.Modified;
                enrollment.IsDeleted = false;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CourseID = new SelectList(db.Course.Where(c => !c.IsDeleted), "CourseID", "Title", enrollment.CourseID);
            ViewBag.StudentID = new SelectList(db.Student.Where(s => !s.IsDeleted), "StudentID", "LastName", enrollment.StudentID);
            return View(enrollment);
        }

        // GET: Enrollments/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enrollment enrollment = db.Enrollment
                .Include(e => e.Course)
                .Include(e => e.Student)
                .FirstOrDefault(e => e.EnrollmentID == id && !e.IsDeleted);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            return View(enrollment);
        }

        // POST: Enrollments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Enrollment enrollment = db.Enrollment.Find(id);
            enrollment.IsDeleted = true; // Logical deletion
            db.SaveChanges();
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