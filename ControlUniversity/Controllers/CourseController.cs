using NPOI.SS.UserModel;

using NPOI.XSSF.UserModel;

﻿using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using ControlUniversity.DAL;
using ControlUniversity.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ControlUniversity.Controllers
{
    public class CourseController : Controller
    {
        private SchoolContext db = new SchoolContext();

        // GET: Course
        public ActionResult Index()
        {
            return View(db.Courses.ToList());
        }

        // GET: Course/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Course course = db.Courses.Find(id);
            if (course == null)
            {
                return HttpNotFound();
            }
            return View(course);
        }

        // GET: Course/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CourseID,Title,Credits,CoverImageName,UploadFile,DayOfWeek,TimeSlot,Classroom,CoverImageName,UploadFile")] Course course)
        {
            if (ModelState.IsValid)
            {
                // 1. 判断用户是否选择了上传文件
                if (course.UploadFile != null && course.UploadFile.ContentLength > 0)
                {
                    // 2. 提取文件后缀（如 .jpg/.png）
                    string fileExtension = Path.GetExtension(course.UploadFile.FileName).ToLower();

                    // 3. 核心安全防御：过滤原始文件名中的非法字符（彻底杜绝 %、#、?、空格、反引号等导致 HTTP 400 Invalid URL 的非法字符）
                    string rawName = Path.GetFileNameWithoutExtension(course.UploadFile.FileName);
                    string safeName = Regex.Replace(rawName, @"[^a-zA-Z0-9_\u4e00-\u9fa5\-]", "_");
                    if (string.IsNullOrWhiteSpace(safeName))
                    {
                        safeName = "course_cover";
                    }

                    // 4. 拼接 GUID 唯一后缀防碰撞
                    string fileName = safeName + "_" + Guid.NewGuid().ToString().Substring(0, 8) + fileExtension;

                    // 5. 将虚拟路径映射为物理绝对路径并落盘
                    string path = Path.Combine(Server.MapPath("~/Uploads/"), fileName);
                    course.UploadFile.SaveAs(path);

                    // 6. 将物理安全文件名持久化到数据库
                    course.CoverImageName = fileName;
                }
                db.Courses.Add(course);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(course);
        }

        // GET: Course/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Course course = db.Courses.Find(id);
            if (course == null)
            {
                return HttpNotFound();
            }
            return View(course);
        }

        // POST: Course/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CourseID,Title,Credits,CoverImageName,UploadFile,DayOfWeek,TimeSlot,Classroom,CoverImageName,UploadFile")] Course course)
        {
            if (ModelState.IsValid)
            {
                // 如果用户本次上传了新图片
                if (course.UploadFile != null && course.UploadFile.ContentLength > 0)
                {
                    // 1. 核心考点：如果原本有旧图片，从物理硬盘中将其删除，杜绝垃圾积累
                    if (!string.IsNullOrEmpty(course.CoverImageName))
                    {
                        string oldPath = Path.Combine(Server.MapPath("~/Uploads/"), course.CoverImageName);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    // 2. 过滤原始文件名中的非法字符
                    string fileExtension = Path.GetExtension(course.UploadFile.FileName).ToLower();
                    string rawName = Path.GetFileNameWithoutExtension(course.UploadFile.FileName);
                    string safeName = Regex.Replace(rawName, @"[^a-zA-Z0-9_\u4e00-\u9fa5\-]", "_");
                    if (string.IsNullOrWhiteSpace(safeName))
                    {
                        safeName = "course_cover";
                    }

                    // 3. 将新图片写入物理硬盘
                    string fileName = safeName + "_" + Guid.NewGuid().ToString().Substring(0, 8) + fileExtension;
                    string path = Path.Combine(Server.MapPath("~/Uploads/"), fileName);
                    course.UploadFile.SaveAs(path);

                    // 4. 更新为新文件名
                    course.CoverImageName = fileName;
                }

                db.Entry(course).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(course);
        }

        // GET: Course/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Course course = db.Courses.Find(id);
            if (course == null)
            {
                return HttpNotFound();
            }
            return View(course);
        }

        // POST: Course/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Course course = db.Courses.Find(id);
            if (course != null)
            {
                // 彻底清理磁盘物理图片
                if (!string.IsNullOrEmpty(course.CoverImageName))
                {
                    string oldPath = Path.Combine(Server.MapPath("~/Uploads/"), course.CoverImageName);
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }
                db.Courses.Remove(course);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // GET: Course/PrintCourses
        public ActionResult PrintCourses()
        {
            // 1. 准备 PDF 文档和文件保存路径
            Document document = new Document(PageSize.A4, 25, 25, 30, 30); 
            var filePath = Server.MapPath("~/Uploads/"); 
            if (!Directory.Exists(filePath))
            {
                Directory.CreateDirectory(filePath);
            }
            string fileName = DateTime.Now.ToString("yyyyMMddHHmmss") + "_CourseReport.pdf";
            string filePathName = Path.Combine(filePath, fileName);
            PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePathName, FileMode.Create));
            document.Open();

            // 2. 设置中文字体（Windows 自带黑体，并支持 IDENTITY_H 解决中文乱码）
            string fontPath = Environment.GetFolderPath(Environment.SpecialFolder.Fonts) + "\\simhei.ttf";
            BaseFont bfHei = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            
            Font titleFont = new Font(bfHei, 18, Font.BOLD, BaseColor.BLACK);
            Font headerFont = new Font(bfHei, 12, Font.BOLD, BaseColor.WHITE);
            Font cellFont = new Font(bfHei, 11, Font.NORMAL, BaseColor.BLACK);
            // 新增：超链接字体（蓝色、带下划线）
            Font linkFont = new Font(bfHei, 11, Font.UNDERLINE, new BaseColor(0, 102, 204)); 

            // 3. 添加 PDF 大标题
            Paragraph title = new Paragraph("Contoso 大学 - 课程资源报表", titleFont);
            title.Alignment = Element.ALIGN_CENTER;
            document.Add(title);
            document.Add(new Paragraph("\n"));

            // 4. 创建表格（由原来的3列扩展为4列）
            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100; 
            // 调整列宽比例：封面(1.5) 课程名(4) 学分(1.5) 操作(1.5)
            table.SetWidths(new float[] { 1.5f, 4f, 1.5f, 1.5f }); 

            // 5. 设置表头单元格
            PdfPCell header1 = new PdfPCell(new Phrase("封面", headerFont));
            PdfPCell header2 = new PdfPCell(new Phrase("课程名称", headerFont));
            PdfPCell header3 = new PdfPCell(new Phrase("学分", headerFont));
            PdfPCell header4 = new PdfPCell(new Phrase("操作", headerFont));
            
            BaseColor headerBgColor = new BaseColor(51, 122, 183); 
            header1.BackgroundColor = headerBgColor; header1.HorizontalAlignment = Element.ALIGN_CENTER; header1.Padding = 10;
            header2.BackgroundColor = headerBgColor; header2.HorizontalAlignment = Element.ALIGN_CENTER; header2.Padding = 10;
            header3.BackgroundColor = headerBgColor; header3.HorizontalAlignment = Element.ALIGN_CENTER; header3.Padding = 10;
            header4.BackgroundColor = headerBgColor; header4.HorizontalAlignment = Element.ALIGN_CENTER; header4.Padding = 10;
            table.AddCell(header1);
            table.AddCell(header2);
            table.AddCell(header3);
            table.AddCell(header4);

            // 6. 读取数据（贪婪加载学生信息）
            // 注意：这里需要引入 System.Data.Entity 命名空间才能使用 Include
            List<Course> courses = db.Courses.Include(c => c.Enrollments.Select(e => e.Student)).ToList();

            // 7. 遍历课程数据，生成表格内容
            foreach (Course course in courses)
            {
                // --- 第一列：封面图片 ---
                PdfPCell imgCell;
                if (!string.IsNullOrEmpty(course.CoverImageName))
                {
                    string imgPath = Server.MapPath("~/Uploads/" + course.CoverImageName);
                    if (System.IO.File.Exists(imgPath))
                    {
                        iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(imgPath);
                        img.ScaleToFit(80f, 80f); 
                        imgCell = new PdfPCell(img, true); 
                    }
                    else { imgCell = new PdfPCell(new Phrase("图片丢失", cellFont)); }
                }
                else { imgCell = new PdfPCell(new Phrase("暂无封面", cellFont)); }
                imgCell.HorizontalAlignment = Element.ALIGN_CENTER; imgCell.VerticalAlignment = Element.ALIGN_MIDDLE; imgCell.Padding = 5;
                table.AddCell(imgCell);

                // --- 第二列：课程名称 ---
                PdfPCell titleCell = new PdfPCell(new Phrase(course.Title, cellFont));
                titleCell.VerticalAlignment = Element.ALIGN_MIDDLE; titleCell.Padding = 10;
                table.AddCell(titleCell);

                // --- 第三列：学分 ---
                PdfPCell creditsCell = new PdfPCell(new Phrase(course.Credits.ToString(), cellFont));
                creditsCell.HorizontalAlignment = Element.ALIGN_CENTER; creditsCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                table.AddCell(creditsCell);

                // --- 第四列：内部跳转超链接 ---
                PdfPCell linkCell = new PdfPCell();
                linkCell.HorizontalAlignment = Element.ALIGN_CENTER; linkCell.VerticalAlignment = Element.ALIGN_MIDDLE; linkCell.Padding = 10;
                // 定义一个独一无二的锚点名称（比如：Course_1050）
                string anchorName = "Course_" + course.CourseID;
                
                // 创建一个文本块，并设置跳转目标
                Chunk linkChunk = new Chunk("查看学生>>", linkFont);
                linkChunk.SetLocalGoto(anchorName); // 核心代码：设置点击跳转的目的地
                
                // 将 Chunk 添加到单元格中
                Paragraph linkPara = new Paragraph(linkChunk);
                linkCell.AddElement(linkPara);
                table.AddCell(linkCell);
            }
            document.Add(table);
            
            // =================================================================
            // 8. 开始生成“学生名单明细”区域
            // =================================================================
            document.NewPage(); // 另起一页，保持报表整洁
            Paragraph subTitle = new Paragraph("各课程学生名单明细", titleFont);
            subTitle.Alignment = Element.ALIGN_CENTER;
            document.Add(subTitle);
            document.Add(new Paragraph("\n"));
            foreach (Course course in courses)
            {
                // 1. 设置锚点（放置一个隐形书签，对应第一页的按钮点击位置）
                string anchorName = "Course_" + course.CourseID;
                Chunk anchorChunk = new Chunk("", cellFont);
                anchorChunk.SetLocalDestination(anchorName); // 核心代码：标记目的地
                document.Add(new Paragraph(anchorChunk));

                // 2. 打印课程标题（蓝色加大号字体）
                Paragraph courseHeader = new Paragraph($"{course.Title} (课程编号: {course.CourseID})", new Font(bfHei, 14, Font.BOLD, new BaseColor(51, 122, 183)));
                document.Add(courseHeader);
                document.Add(new Paragraph("\n"));

                // 3. 打印该课程下的学生表格
                PdfPTable studentTable = new PdfPTable(3); // 学号、姓名、入学日期
                studentTable.WidthPercentage = 90; // 稍窄一点
                studentTable.SetWidths(new float[] { 2f, 3f, 3f });
                
                // 学生表头
                studentTable.AddCell(new PdfPCell(new Phrase("学号", headerFont)) { BackgroundColor = BaseColor.GRAY, Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                studentTable.AddCell(new PdfPCell(new Phrase("姓名", headerFont)) { BackgroundColor = BaseColor.GRAY, Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                studentTable.AddCell(new PdfPCell(new Phrase("入学日期", headerFont)) { BackgroundColor = BaseColor.GRAY, Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });

                // 遍历学生并填入表格
                if (course.Enrollments != null && course.Enrollments.Any())
                {
                    foreach (var enrollment in course.Enrollments)
                    {
                        if (enrollment.Student != null)
                        {
                            studentTable.AddCell(new PdfPCell(new Phrase(enrollment.Student.ID.ToString(), cellFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                            studentTable.AddCell(new PdfPCell(new Phrase(enrollment.Student.LastName + " " + enrollment.Student.FirstMidName, cellFont)) { Padding = 5 });
                            studentTable.AddCell(new PdfPCell(new Phrase(enrollment.Student.EnrollmentDate.ToString("yyyy-MM-dd"), cellFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                        }
                    }
                }
                else
                {
                    // 如果该课程没有学生，合并单元格显示提示
                    PdfPCell emptyCell = new PdfPCell(new Phrase("该课程暂无学生报名", cellFont));
                    emptyCell.Colspan = 3;
                    emptyCell.HorizontalAlignment = Element.ALIGN_CENTER;
                    emptyCell.Padding = 10;
                    studentTable.AddCell(emptyCell);
                }
                document.Add(studentTable);
                document.Add(new Paragraph("\n\n")); // 每个课程之间留足空白
            }
            document.Close();
            writer.Close();
            FileStream fs = new FileStream(filePathName, FileMode.Open, FileAccess.Read);
            return File(fs, "application/pdf", fileName);
        }

        
        // ==================== 第十八讲：Excel 导出与导入实战 ====================

        // GET: Course/ExportToExcel
        public ActionResult ExportToExcel()
        {
            try
            {
                // 1. 从数据库获取课程数据
                List<Course> courses = db.Courses.ToList();

                // 2. 创建一个新的 Excel 工作簿 (xlsx 格式)
                IWorkbook workbook = new XSSFWorkbook();

                // 3. 创建一个工作表，命名为 "Courses"
                ISheet sheet = workbook.CreateSheet("课程清单");

                // 创建标题行样式
                ICellStyle headerStyle = workbook.CreateCellStyle();
                IFont headerFont = workbook.CreateFont();
                headerFont.IsBold = true;
                headerFont.FontHeightInPoints = 11;
                headerStyle.SetFont(headerFont);
                headerStyle.Alignment = HorizontalAlignment.Center;
                headerStyle.VerticalAlignment = VerticalAlignment.Center;

                // 4. 创建表头行 (第 0 行)
                IRow headerRow = sheet.CreateRow(0);
                string[] headers = { "课程编号", "课程名称", "学分" };
                for (int c = 0; c < headers.Length; c++)
                {
                    ICell cell = headerRow.CreateCell(c);
                    cell.SetCellValue(headers[c]);
                    cell.CellStyle = headerStyle;
                }

                // 数据行样式
                ICellStyle dataStyle = workbook.CreateCellStyle();
                dataStyle.VerticalAlignment = VerticalAlignment.Center;

                // 5. 遍历数据，填充内容
                for (int i = 0; i < courses.Count; i++)
                {
                    IRow row = sheet.CreateRow(i + 1);
                    
                    ICell cellId = row.CreateCell(0);
                    cellId.SetCellValue(courses[i].CourseID);
                    cellId.CellStyle = dataStyle;

                    ICell cellTitle = row.CreateCell(1);
                    cellTitle.SetCellValue(courses[i].Title ?? "");
                    cellTitle.CellStyle = dataStyle;

                    ICell cellCredits = row.CreateCell(2);
                    cellCredits.SetCellValue(courses[i].Credits);
                    cellCredits.CellStyle = dataStyle;
                }

                // 自动调整列宽
                for (int c = 0; c < 3; c++)
                {
                    sheet.AutoSizeColumn(c);
                }

                // 6. 将工作簿写入内存流，并返回给浏览器下载
                using (var exportData = new MemoryStream())
                {
                    workbook.Write(exportData);
                    var bytes = exportData.ToArray();
                    return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Course_Export.xlsx");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Excel 导出异常：" + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // POST: Course/ImportFromExcel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ImportFromExcel(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
            {
                TempData["ErrorMessage"] = "请选择一个有效的 Excel 文件（.xlsx 或 .xls）！";
                return RedirectToAction("Index");
            }

            int addedCount = 0;
            int updatedCount = 0;

            try
            {
                using (var stream = file.InputStream)
                {
                    IWorkbook workbook = WorkbookFactory.Create(stream);
                    ISheet sheet = workbook.GetSheetAt(0);

                    for (int i = 1; i <= sheet.LastRowNum; i++)
                    {
                        IRow row = sheet.GetRow(i);
                        if (row == null) continue;

                        // 读取第 0 列：课程编号
                        var courseIdCell = row.GetCell(0);
                        int courseId = 0;
                        if (courseIdCell != null)
                        {
                            if (courseIdCell.CellType == CellType.Numeric)
                                courseId = (int)courseIdCell.NumericCellValue;
                            else if (int.TryParse(courseIdCell.StringCellValue, out int parsedId))
                                courseId = parsedId;
                        }

                        if (courseId <= 0) continue;

                        // 读取第 1 列：课程名称
                        var titleCell = row.GetCell(1);
                        string title = titleCell != null ? (titleCell.CellType == CellType.String ? titleCell.StringCellValue : titleCell.ToString()) : null;

                        if (string.IsNullOrWhiteSpace(title)) continue;

                        // 读取第 2 列：学分
                        var creditsCell = row.GetCell(2);
                        int credits = 0;
                        if (creditsCell != null)
                        {
                            if (creditsCell.CellType == CellType.Numeric)
                                credits = (int)creditsCell.NumericCellValue;
                            else if (int.TryParse(creditsCell.StringCellValue, out int parsedCredits))
                                credits = parsedCredits;
                        }

                        // 检查数据库是否已存在该课程
                        var existingCourse = db.Courses.Find(courseId);
                        if (existingCourse == null)
                        {
                            Course course = new Course
                            {
                                CourseID = courseId,
                                Title = title.Trim(),
                                Credits = credits
                            };
                            db.Courses.Add(course);
                            addedCount++;
                        }
                        else
                        {
                            // 存在则更新信息
                            existingCourse.Title = title.Trim();
                            existingCourse.Credits = credits;
                            db.Entry(existingCourse).State = EntityState.Modified;
                            updatedCount++;
                        }
                    }
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = $"Excel 导入成功！新增 {addedCount} 门课程，更新 {updatedCount} 门课程。";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "导入处理失败：" + ex.Message;
                return RedirectToAction("Index");
            }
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