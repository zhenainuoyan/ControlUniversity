﻿using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Web;

namespace ControlUniversity.Models
{
    // 继承 ValidationAttribute，重写 IsValid 逻辑
    public class ValidateFileAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            // 1. 限制文件最大为 4MB (1MB = 1024KB, 1KB = 1024字节)
            int MaxContentLength = 1024 * 1024 * 4;

            // 2. 限制白名单图片后缀
            string[] AllowedFileExtensions = new string[] { ".jpg", ".jpeg", ".gif", ".png" };

            var file = value as HttpPostedFileBase;

            // 如果用户本次没有上传文件（非必填），直接放行
            if (file == null)
                return true;

            // 校验扩展名
            string extension = Path.GetExtension(file.FileName).ToLower();
            if (!AllowedFileExtensions.Contains(extension))
            {
                ErrorMessage = "请上传正确的图片格式：" + string.Join(", ", AllowedFileExtensions);
                return false;
            }
            // 校验文件大小
            else if (file.ContentLength > MaxContentLength)
            {
                ErrorMessage = "上传图片过大，不能超过 4MB";
                return false;
            }

            return true;
        }
    }
}
