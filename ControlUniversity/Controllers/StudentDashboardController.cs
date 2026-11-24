using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using ControlUniversity.DAL;

namespace ControlUniversity.Controllers
{
    public class StudentDashboardController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // GET: /StudentDashboard/Index
        public ActionResult Index()
        {
            // 与你 AuthController 的 Session 登录逻辑保持一致
            if (Session["UserName"] == null)
            {
                TempData["ErrorMessage"] = "请先登录后查看我的课表！";
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.UserName = Session["UserName"].ToString();
            return View();
        }

        // GET: /StudentDashboard/GetMySchedule
        [HttpGet]
        public JsonResult GetMySchedule()
        {
            // 说明：你的登录账号存在 tb_user 表，选课记录关联的是 Student 表的 StudentID。
            // 实训演示阶段先按文档取 StudentID == 1 的选课记录；如果 1 号没数据，自动兜底取表里第一个有选课的学生
            int targetStudentId = 1;
            if (!db.Enrollments.Any(e => e.StudentID == targetStudentId))
            {
                var firstEnrollment = db.Enrollments.FirstOrDefault();
                if (firstEnrollment != null)
                {
                    targetStudentId = firstEnrollment.StudentID;
                }
            }

            var schedule = db.Enrollments
                .Include(e => e.Course)
                .Where(e => e.StudentID == targetStudentId
                         && e.Course.DayOfWeek >= 1 && e.Course.DayOfWeek <= 7
                         && e.Course.TimeSlot >= 1 && e.Course.TimeSlot <= 5)
                .Select(e => new
                {
                    courseId = e.Course.CourseID,
                    courseName = e.Course.Title,
                    day = e.Course.DayOfWeek,
                    slot = e.Course.TimeSlot,
                    classroom = e.Course.Classroom ?? "待定教室"
                })
                .ToList();

            return Json(schedule, JsonRequestBehavior.AllowGet);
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