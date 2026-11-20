﻿﻿using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Web.Mvc;
using ControlUniversity.Models;
using ControlUniversity.Services;
using Newtonsoft.Json;

namespace ControlUniversity.Controllers
{
    public class AuthController : Controller
    {
        private string GetConnectionString()
        {
            var conn = ConfigurationManager.ConnectionStrings["SchoolContext"];
            return conn != null ? conn.ConnectionString : "Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=ControlUniversity1;Integrated Security=True";
        }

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

            // 2. 校验数据库 tb_user 表中注册的用户
            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT TOP 1 name, address FROM tb_user WHERE name = @name AND password = @password", conn);
                    cmd.Parameters.AddWithValue("@name", username.Trim());
                    cmd.Parameters.AddWithValue("@password", password.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Session["UserName"] = username;
                            Session["Role"] = "注册学员";
                            Session["LoginTime"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
                            Session["UserAddress"] = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";

                            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                            {
                                return Redirect(returnUrl);
                            }

                            return RedirectToAction("Index", "Course");
                        }
                    }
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
                // 1. 调用高德 Web 服务 API，将文字地址解析为经纬度
                var (lng, lat) = await AmapHelper.GetLocationAsync(model.Address);

                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();

                    // 检查用户名是否已存在
                    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM tb_user WHERE name = @name", conn);
                    checkCmd.Parameters.AddWithValue("@name", model.Username.Trim());
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        ModelState.AddModelError("Username", "该账号名称已被注册，请更换其他账号名称");
                        return View(model);
                    }

                    // 2. 写入主库 tb_user 表（包含 Lng 和 Lat）
                    var insertCmd = new SqlCommand(
                        "INSERT INTO tb_user (name, password, address, tel, email, Lng, Lat) VALUES (@name, @password, @address, @tel, @email, @lng, @lat)", conn);
                    insertCmd.Parameters.AddWithValue("@name", model.Username.Trim());
                    insertCmd.Parameters.AddWithValue("@password", model.Password.Trim());
                    insertCmd.Parameters.AddWithValue("@address", (object)model.Address ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@tel", (object)model.Tel ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@email", (object)model.Email ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@lng", (object)lng ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@lat", (object)lat ?? DBNull.Value);

                    insertCmd.ExecuteNonQuery();

                    // 3. 同步写入 aspnet-MvcMovie 数据库（同样补上 Lng 和 Lat）
                    try
                    {
                        using (var connMovie = new SqlConnection("Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=aspnet-MvcMovie;Integrated Security=True"))
                        {
                            connMovie.Open();
                            var insertMovieCmd = new SqlCommand(
                                "INSERT INTO tb_user (name, password, address, tel, email, Lng, Lat) VALUES (@name, @password, @address, @tel, @email, @lng, @lat)", connMovie);
                            insertMovieCmd.Parameters.AddWithValue("@name", model.Username.Trim());
                            insertMovieCmd.Parameters.AddWithValue("@password", model.Password.Trim());
                            insertMovieCmd.Parameters.AddWithValue("@address", (object)model.Address ?? DBNull.Value);
                            insertMovieCmd.Parameters.AddWithValue("@tel", (object)model.Tel ?? DBNull.Value);
                            insertMovieCmd.Parameters.AddWithValue("@email", (object)model.Email ?? DBNull.Value);
                            insertMovieCmd.Parameters.AddWithValue("@lng", (object)lng ?? DBNull.Value);
                            insertMovieCmd.Parameters.AddWithValue("@lat", (object)lat ?? DBNull.Value);
                            insertMovieCmd.ExecuteNonQuery();
                        }
                    }
                    catch { }
                }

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
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand(
                        "SELECT uid, name, tel, address, Lng, Lat FROM tb_user WHERE Lng IS NOT NULL AND Lat IS NOT NULL", conn);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            userList.Add(new
                            {
                                uid = reader["uid"],
                                name = reader["name"].ToString(),
                                tel = reader["tel"] != DBNull.Value ? reader["tel"].ToString() : "未填写",
                                address = reader["address"] != DBNull.Value ? reader["address"].ToString() : "未知地址",
                                Lng = Convert.ToDouble(reader["Lng"]),
                                Lat = Convert.ToDouble(reader["Lat"])
                            });
                        }
                    }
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
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand(
                        "SELECT TOP 1 uid, name, tel, email, address, Lng, Lat FROM tb_user WHERE name = @name", conn);
                    cmd.Parameters.AddWithValue("@name", currentUsername.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            profile.Uid = Convert.ToInt32(reader["uid"]);
                            profile.Tel = reader["tel"] != DBNull.Value ? reader["tel"].ToString() : "";
                            profile.Email = reader["email"] != DBNull.Value ? reader["email"].ToString() : "";
                            profile.Address = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";
                            if (reader["Lng"] != DBNull.Value) profile.Lng = Convert.ToDouble(reader["Lng"]);
                            if (reader["Lat"] != DBNull.Value) profile.Lat = Convert.ToDouble(reader["Lat"]);
                        }
                    }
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
            var model = new EditAddressViewModel
            {
                Username = currentUsername
            };

            try
            {
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand(
                        "SELECT TOP 1 uid, tel, address FROM tb_user WHERE name = @name", conn);
                    cmd.Parameters.AddWithValue("@name", currentUsername.Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.Uid = Convert.ToInt32(reader["uid"]);
                            model.Tel = reader["tel"] != DBNull.Value ? reader["tel"].ToString() : "";
                            model.Address = reader["address"] != DBNull.Value ? reader["address"].ToString() : "";
                        }
                    }
                }
            }
            catch (Exception) { }

            // 智能拆分原地址以供前端省市区下拉框回显
            if (!string.IsNullOrWhiteSpace(model.Address))
            {
                var parts = model.Address.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 1) model.DefaultProvince = parts[0];
                if (parts.Length >= 2) model.DefaultCity = parts[1];
                if (parts.Length >= 3) model.DefaultDistrict = parts[2];
                if (parts.Length >= 4)
                {
                    model.DefaultStreet = string.Join(" ", parts, 3, parts.Length - 3);
                }
            }

            return View(model);
        }

        // POST: /Auth/EditAddress
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditAddress(string address, string tel)
        {
            if (Session["UserName"] == null)
            {
                TempData["ErrorMessage"] = "登录超时，请重新登录！";
                return RedirectToAction("Login", "Auth");
            }

            string currentUsername = Session["UserName"].ToString();

            if (string.IsNullOrWhiteSpace(address))
            {
                ViewBag.ErrorMessage = "联系地址不能为空！";
                return View(new EditAddressViewModel { Username = currentUsername, Address = address, Tel = tel });
            }

            try
            {
                // 1. 调用高德 Web 服务 API 解析经纬度
                var (lng, lat) = await AmapHelper.GetLocationAsync(address);

                // 2. 更新 ControlUniversity1 数据库
                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand(
                        "UPDATE tb_user SET address = @address, tel = @tel, Lng = @lng, Lat = @lat WHERE name = @name", conn);
                    cmd.Parameters.AddWithValue("@address", address.Trim());
                    cmd.Parameters.AddWithValue("@tel", (object)tel ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lng", (object)lng ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lat", (object)lat ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@name", currentUsername.Trim());

                    int rows = cmd.ExecuteNonQuery();

                    // 如果是管理员且在 tb_user 中尚无记录，则自动插入一条
                    if (rows == 0)
                    {
                        var insertCmd = new SqlCommand(
                            "INSERT INTO tb_user (name, password, address, tel, Lng, Lat) VALUES (@name, '123456', @address, @tel, @lng, @lat)", conn);
                        insertCmd.Parameters.AddWithValue("@name", currentUsername.Trim());
                        insertCmd.Parameters.AddWithValue("@address", address.Trim());
                        insertCmd.Parameters.AddWithValue("@tel", (object)tel ?? DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@lng", (object)lng ?? DBNull.Value);
                        insertCmd.Parameters.AddWithValue("@lat", (object)lat ?? DBNull.Value);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                // 3. 同步更新 aspnet-MvcMovie 数据库
                try
                {
                    using (var connMovie = new SqlConnection("Data Source=(LocalDb)\\MSSQLLocalDB;Initial Catalog=aspnet-MvcMovie;Integrated Security=True"))
                    {
                        connMovie.Open();
                        var updateMovieCmd = new SqlCommand(
                            "UPDATE tb_user SET address = @address, tel = @tel, Lng = @lng, Lat = @lat WHERE name = @name", connMovie);
                        updateMovieCmd.Parameters.AddWithValue("@address", address.Trim());
                        updateMovieCmd.Parameters.AddWithValue("@tel", (object)tel ?? DBNull.Value);
                        updateMovieCmd.Parameters.AddWithValue("@lng", (object)lng ?? DBNull.Value);
                        updateMovieCmd.Parameters.AddWithValue("@lat", (object)lat ?? DBNull.Value);
                        updateMovieCmd.Parameters.AddWithValue("@name", currentUsername.Trim());
                        updateMovieCmd.ExecuteNonQuery();
                    }
                }
                catch { }

                Session["UserAddress"] = address;
                string coordMsg = lng.HasValue ? $"（最新坐标: {lng.Value:F6}, {lat.Value:F6}）" : "（未获取到坐标）";
                TempData["SuccessMessage"] = $"地址修改成功！高德地图已实时解析更新{coordMsg}。";
                return RedirectToAction("Profile", "Auth");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "保存地址失败：" + ex.Message;
                return View(new EditAddressViewModel { Username = currentUsername, Address = address, Tel = tel });
            }
        }

        #region 省市区三级联动 AJAX 接口

        // GET: /Auth/GetProvinces
        [HttpGet]
        public JsonResult GetProvinces()
        {
            var list = AreaService.GetProvinces();
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: /Auth/GetCities
        [HttpGet]
        public JsonResult GetCities(string provinceCode)
        {
            if (string.IsNullOrWhiteSpace(provinceCode))
            {
                return Json(new List<AreaItem>(), JsonRequestBehavior.AllowGet);
            }
            var list = AreaService.GetCities(provinceCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        // GET: /Auth/GetDistricts
        [HttpGet]
        public JsonResult GetDistricts(string cityCode)
        {
            if (string.IsNullOrWhiteSpace(cityCode))
            {
                return Json(new List<AreaItem>(), JsonRequestBehavior.AllowGet);
            }
            var list = AreaService.GetDistricts(cityCode);
            return Json(list, JsonRequestBehavior.AllowGet);
        }

        #endregion

        // GET: /Auth/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login", "Auth");
        }
    }
}