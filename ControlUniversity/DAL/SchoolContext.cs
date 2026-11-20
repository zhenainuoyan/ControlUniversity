﻿using ControlUniversity.Models;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace ControlUniversity.DAL
{
    public class SchoolContext : DbContext
    {
        // 1. 构造函数：告诉 EF 去 Web.config 里找名叫 "SchoolContext" 的连接字符串
        public SchoolContext() : base("SchoolContext")
        {
        }

        // 2. 声明数据集：告诉 EF 数据库里要有这三张表
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Course> Courses { get; set; }

        // 3. 模型创建规则：移除“表名复数约定”
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }
    }
}
