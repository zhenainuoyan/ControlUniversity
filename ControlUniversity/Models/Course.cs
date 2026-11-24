﻿using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Web;
using System.ComponentModel; // 新增：用于 DisplayName

namespace ControlUniversity.Models
{
    public class Course
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int CourseID { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
        // ================= 新增：课表时间与教室字段 =================
        [DisplayName("星期几 (1-7)")]
        public int DayOfWeek { get; set; } // 1代表周一，7代表周日

        [DisplayName("第几大节 (1-5)")]
        public int TimeSlot { get; set; }  // 1代表第1-2节，以此类推

        [DisplayName("上课教室")]
        public string Classroom { get; set; }

        // 1. 存入数据库的物理列：只保存图片的唯一文件名（如 abc_1234.jpg）
        public string CoverImageName { get; set; }
        public virtual ICollection<Enrollment> Enrollments { get; set; }
        // ================= 2. 核心考点：接收上传文件的内存载体 =================
        [Display(Name = "课程封面")]
        [ValidateFile] // 稍后步骤 2 编写的自定义验证特性标签
        [NotMapped]    // 核心考点：告诉 EF 不要将其作为数据库列，仅用于内存中接收文件

        public HttpPostedFileBase UploadFile { get; set; }
    }
}