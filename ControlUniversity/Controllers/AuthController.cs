using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using ControlUniversity.DAL;
using ControlUniversity.Models;
using ControlUniversity.Services;
using Newtonsoft.Json;

namespace ControlUniversity.Controllers
{
    public class AuthController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // GET: /Auth/Login
        [HttpGet]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: /Auth/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password, string returnUrl)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ViewBag.ErrorMessage = "请输入用户名和密码！";
                ViewBag.ReturnUrl = returnUrl;
                return View();
            }

            // 1. 内置默认管理员与教师账号
            if ((username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password == "123456") ||
                (username.Equals("teacher", StringComparison.OrdinalIgnoreCase) && password == "123456"))
            {
                Session["UserName"] = username;
                Session["Role"] = username.Equals("admin", StringComparison.OrdinalIgnoreCase) ? "系统管理员" : "教务教师";
                Session["LoginTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Course");
            }

            // 2. EF6 校验数据库 tb_user 表中注册的用户
            try
            {
                string uname = username.Trim();
                string pwd = password.Trim();
                var user = db.Users.FirstOrDefault(u => u.name == uname && u.password == pwd);
                if (user != null)
                {
                    Session["UserName"] = user.name;
                    Session["Role"] = "注册学员";
                    Session["LoginTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                    Session["UserAddress"] = user.address ?? "";

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "StudentDashboard");
                }
            }
            catch (Exception)
            {
                // 若数据库查询异常，优雅降级
            }

            ViewBag.ErrorMessage = "账号或密码错误（默认管理员账号: admin / 123456，也可使用注册的账号登录）";
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // GET: /Auth/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: /Auth/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                string uname = model.Username.Trim();
                if (db.Users.Any(u => u.name == uname))
                {
                    ModelState.AddModelError("Username", "该账号名称已被注册，请更换其他账号名称");
                    return View(model);
                }

                // 1. 调用高德 Web 服务 API，将文字地址解析为经纬度
                var (lng, lat) = await AmapHelper.GetLocationAsync(model.Address);

                // 2. EF6 写入 tb_user 表（包含省市区外键 ID 与坐标）
                var user = new User
                {
                    name = uname,
                    password = model.Password.Trim(),
                    tel = model.Tel,
                    email = model.Email,
                    address = model.Address,
                    ProvinceID = model.ProvinceID,
                    CityID = model.CityID,
                    DistrictID = model.DistrictID,
                    Lng = lng,
                    Lat = lat
                };

                db.Users.Add(user);
                db.SaveChanges();

                TempData["SuccessMessage"] = $"注册成功！账号【{model.Username}】已录入数据库（坐标：{lng}, {lat}），请直接登录。";
                return RedirectToAction("Login", "Auth");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "注册写入数据库失败：" + ex.Message);
                return View(model);
            }
        }

        // GET: /Auth/UserMap （管理员用户分布地图看板）
        [HttpGet]
        public ActionResult UserMap()
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "系统管理员")
            {
                TempData["ErrorMessage"] = "无权访问：用户地图看板仅限系统管理员查看！";
                return RedirectToAction("Login", "Auth");
            }

            var userList = new List<object>();

            try
            {
                var users = db.Users
                    .Where(u => u.Lng != null && u.Lat != null)
                    .ToList();

                foreach (var u in users)
                {
                    userList.Add(new
                    {
                        uid = u.uid,
                        name = u.name,
                        tel = !string.IsNullOrEmpty(u.tel) ? u.tel : "未填写",
                        address = !string.IsNullOrEmpty(u.address) ? u.address : "未知地址",
                        Lng = u.Lng.Value,
                        Lat = u.Lat.Value
                    });
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "读取用户坐标数据失败：" + ex.Message;
            }

            ViewBag.UserListJson = JsonConvert.SerializeObject(userList);
            ViewBag.UserCount = userList.Count;
            return View();
        }

        // GET: /Auth/Profile （个人中心）
        [HttpGet]
        public new ActionResult Profile()
        {
            if (Session["UserName"] == null)
            {
                TempData["ErrorMessage"] = "请先登录后访问个人中心！";
                return RedirectToAction("Login", "Auth");
            }

            string currentUsername = Session["UserName"].ToString();
            string role = Session["Role"] != null ? Session["Role"].ToString() : "用户";
            string loginTime = Session["LoginTime"] != null ? Session["LoginTime"].ToString() : DateTime.Now.ToString("yyyy-MM-dd HH:mm");

            var profile = new UserProfileViewModel
            {
                Username = currentUsername,
                Role = role,
                LoginTime = loginTime
            };

            try
            {
                var user = db.Users.FirstOrDefault(u => u.name == currentUsername);
                if (user != null)
                {
                    profile.Uid = user.uid;
                    profile.Tel = user.tel ?? "";
                    profile.Email = user.email ?? "";
                    profile.Address = user.address ?? "";
                    profile.ProvinceID = user.ProvinceID;
                    profile.CityID = user.CityID;
                    profile.DistrictID = user.DistrictID;
                    profile.Lng = user.Lng;
                    profile.Lat = user.Lat;
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "获取个人资料失败：" + ex.Message;
            }

            return View(profile);
        }

        // GET: /Auth/EditAddress （修改联系地址与回显）
        [HttpGet]
        public ActionResult EditAddress()
        {
            if (Session["UserName"] == null)
            {
                TempData["ErrorMessage"] = "请先登录后进行地址修改！";
                return RedirectToAction("Login", "Auth");
            }

            string currentUsername = Session["UserName"].ToString();
            var user = db.Users.FirstOrDefault(u => u.name == currentUsername);

            var model = new EditAddressViewModel
            {
                Uid = user?.uid ?? 0,
                Username = currentUsername,
                Tel = user?.tel ?? "",
                Address = user?.address ?? "",
                ProvinceID = user?.ProvinceID,
                CityID = user?.CityID,
                DistrictID = user?.DistrictID
            };

            // 智能拆分街道门牌（前三级若为标准三级联动，则第4部分为详细街道）
            if (!string.IsNullOrWhiteSpace(model.Address))
            {
                var parts = model.Address.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 4)
                {
                    model.DefaultStreet = string.Join(" ", parts, 3, parts.Length - 3);
                }
                else if (parts.Length > 0 && !user.ProvinceID.HasValue)
                {
                    if (parts.Length >= 1) model.DefaultProvince = parts[0];
                    if (parts.Length >= 2) model.DefaultCity = parts[1];
                    if (parts.Length >= 3) model.DefaultDistrict = parts[2];
                }
            }

            return View(model);
        }

        // POST: /Auth/EditAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditAddress(EditAddressViewModel model)
        {
            if (Session["UserName"] == null)
            {
                TempData["ErrorMessage"] = "登录超时，请重新登录！";
                return RedirectToAction("Login", "Auth");
            }

            string currentUsername = Session["UserName"].ToString();

            if (string.IsNullOrWhiteSpace(model.Address))
            {
                ViewBag.ErrorMessage = "联系地址不能为空！";
                model.Username = currentUsername;
                return View(model);
            }

            try
            {
                // 1. 调用高德 Web 服务 API 解析经纬度
                var (lng, lat) = await AmapHelper.GetLocationAsync(model.Address);

                // 2. EF6 更新当前用户
                var user = db.Users.FirstOrDefault(u => u.name == currentUsername);
                if (user != null)
                {
                    user.tel = model.Tel;
                    user.address = model.Address?.Trim();
                    user.ProvinceID = model.ProvinceID;
                    user.CityID = model.CityID;
                    user.DistrictID = model.DistrictID;
                    user.Lng = lng;
                    user.Lat = lat;
                }
                else
                {
                    // 若管理员在 tb_user 中无记录，自动补充新增
                    user = new User
                    {
                        name = currentUsername,
                        password = "123456",
                        tel = model.Tel,
                        address = model.Address?.Trim(),
                        ProvinceID = model.ProvinceID,
                        CityID = model.CityID,
                        DistrictID = model.DistrictID,
                        Lng = lng,
                        Lat = lat
                    };
                    db.Users.Add(user);
                }

                db.SaveChanges();

                Session["UserAddress"] = model.Address;
                string coordMsg = lng.HasValue ? $"（最新坐标: {lng.Value:F6}, {lat.Value:F6}）" : "（未获取到坐标）";
                TempData["SuccessMessage"] = $"地址修改成功！高德地图已实时解析更新{coordMsg}。";
                return RedirectToAction("Profile", "Auth");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "保存地址失败：" + ex.Message;
                model.Username = currentUsername;
                return View(model);
            }
        }

        #region EF6 省市区三级联动 AJAX 接口

        // GET: /Auth/GetProvinces
        [HttpGet]
        public JsonResult GetProvinces()
        {
            var list = db.Provinces
                .OrderBy(p => p.ProvinceID)
                .Select(p => new { Code = p.ProvinceID, Name = p.ProvinceName })
                .ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: /Auth/GetCities
        [HttpGet]
        public JsonResult GetCities(int? provinceCode)
        {
            if (!provinceCode.HasValue)
            {
                return Json(new object[0], JsonRequestBehavior.AllowGet);
            }
            var list = db.Cities
                .Where(c => c.ProvinceID == provinceCode.Value)
                .OrderBy(c => c.CityID)
                .Select(c => new { Code = c.CityID, Name = c.CityName })
                .ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: /Auth/GetDistricts
        [HttpGet]
        public JsonResult GetDistricts(int? cityCode)
        {
            if (!cityCode.HasValue)
            {
                return Json(new object[0], JsonRequestBehavior.AllowGet);
            }
            var list = db.Districts
                .Where(d => d.CityID == cityCode.Value)
                .OrderBy(d => d.DistrictID)
                .Select(d => new { Code = d.DistrictID, Name = d.DistrictName })
                .ToList();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        #endregion

        // GET: /Auth/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Auth");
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
