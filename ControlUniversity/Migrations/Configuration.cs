namespace ControlUniversity.Migrations
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using ControlUniversity.Models;
    using ControlUniversity.DAL;

    internal sealed class Configuration : DbMigrationsConfiguration<ControlUniversity.DAL.SchoolContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(ControlUniversity.DAL.SchoolContext context)
        {
            // 1. 初始化学生数据
            var students = new List<Student>
            {
                new Student { FirstMidName = "Carson",   LastName = "Alexander", EnrollmentDate = DateTime.Parse("2001-09-01") },
                new Student { FirstMidName = "Meredith", LastName = "Alonso",    EnrollmentDate = DateTime.Parse("2002-09-01") },
                new Student { FirstMidName = "Arturo",   LastName = "Anand",     EnrollmentDate = DateTime.Parse("2003-09-01") },
                new Student { FirstMidName = "Gytis",    LastName = "Barzdukas", EnrollmentDate = DateTime.Parse("2001-09-01") }
            };
            students.ForEach(s => context.Students.AddOrUpdate(p => p.LastName, s));
            context.SaveChanges();

            // 2. 初始化课程数据
            var courses = new List<Course>
            {
                new Course { CourseID = 1050, Title = "Chemistry",      Credits = 3 },
                new Course { CourseID = 4022, Title = "Microeconomics", Credits = 3 },
                new Course { CourseID = 1045, Title = "Calculus",       Credits = 4 },
                new Course { CourseID = 2021, Title = "Composition",    Credits = 3 }
            };
            courses.ForEach(s => context.Courses.AddOrUpdate(p => p.Title, s));
            context.SaveChanges();

            // 3. 初始化选课数据（建立关联）
            var enrollments = new List<Enrollment>
            {
                new Enrollment {
                    StudentID = students.Single(s => s.LastName == "Alexander").ID,
                    CourseID = courses.Single(c => c.Title == "Chemistry").CourseID,
                    Grade = Grade.A
                },
                new Enrollment {
                    StudentID = students.Single(s => s.LastName == "Alexander").ID,
                    CourseID = courses.Single(c => c.Title == "Microeconomics").CourseID,
                    Grade = Grade.C
                },
                new Enrollment {
                    StudentID = students.Single(s => s.LastName == "Alonso").ID,
                    CourseID = courses.Single(c => c.Title == "Calculus").CourseID,
                    Grade = Grade.B
                },
                new Enrollment {
                    StudentID = students.Single(s => s.LastName == "Anand").ID,
                    CourseID = courses.Single(c => c.Title == "Chemistry").CourseID
                }
            };

            foreach (Enrollment e in enrollments)
            {
                var enrollmentInDataBase = context.Enrollments.SingleOrDefault(
                    s => s.StudentID == e.StudentID && s.CourseID == e.CourseID);
                if (enrollmentInDataBase == null)
                {
                    context.Enrollments.Add(e);
                }
            }
            context.SaveChanges();

            // 4. 预置 5 个省份
            var provinces = new List<Province>
            {
                new Province { ProvinceID = 350000, ProvinceName = "福建省" },
                new Province { ProvinceID = 510000, ProvinceName = "四川省" },
                new Province { ProvinceID = 440000, ProvinceName = "广东省" },
                new Province { ProvinceID = 330000, ProvinceName = "浙江省" },
                new Province { ProvinceID = 320000, ProvinceName = "江苏省" }
            };
            provinces.ForEach(p => context.Provinces.AddOrUpdate(x => x.ProvinceID, p));
            context.SaveChanges();

            // 5. 预置 10 个城市
            var cities = new List<City>
            {
                new City { CityID = 350100, CityName = "福州市", ProvinceID = 350000 },
                new City { CityID = 350200, CityName = "厦门市", ProvinceID = 350000 },
                new City { CityID = 510100, CityName = "成都市", ProvinceID = 510000 },
                new City { CityID = 510700, CityName = "绵阳市", ProvinceID = 510000 },
                new City { CityID = 440100, CityName = "广州市", ProvinceID = 440000 },
                new City { CityID = 440300, CityName = "深圳市", ProvinceID = 440000 },
                new City { CityID = 330100, CityName = "杭州市", ProvinceID = 330000 },
                new City { CityID = 330200, CityName = "宁波市", ProvinceID = 330000 },
                new City { CityID = 320100, CityName = "南京市", ProvinceID = 320000 },
                new City { CityID = 320500, CityName = "苏州市", ProvinceID = 320000 }
            };
            cities.ForEach(c => context.Cities.AddOrUpdate(x => x.CityID, c));
            context.SaveChanges();

            // 6. 预置 20 个区县
            var districts = new List<District>
            {
                new District { DistrictID = 350102, DistrictName = "鼓楼区", CityID = 350100 },
                new District { DistrictID = 350104, DistrictName = "仓山区", CityID = 350100 },
                new District { DistrictID = 350203, DistrictName = "思明区", CityID = 350200 },
                new District { DistrictID = 350206, DistrictName = "湖里区", CityID = 350200 },
                new District { DistrictID = 510107, DistrictName = "武侯区", CityID = 510100 },
                new District { DistrictID = 510104, DistrictName = "锦江区", CityID = 510100 },
                new District { DistrictID = 510703, DistrictName = "涪城区", CityID = 510700 },
                new District { DistrictID = 510704, DistrictName = "游仙区", CityID = 510700 },
                new District { DistrictID = 440106, DistrictName = "天河区", CityID = 440100 },
                new District { DistrictID = 440104, DistrictName = "越秀区", CityID = 440100 },
                new District { DistrictID = 440305, DistrictName = "南山区", CityID = 440300 },
                new District { DistrictID = 440304, DistrictName = "福田区", CityID = 440300 },
                new District { DistrictID = 330106, DistrictName = "西湖区", CityID = 330100 },
                new District { DistrictID = 330108, DistrictName = "滨江区", CityID = 330100 },
                new District { DistrictID = 330203, DistrictName = "海曙区", CityID = 330200 },
                new District { DistrictID = 330212, DistrictName = "鄞州区", CityID = 330200 },
                new District { DistrictID = 320102, DistrictName = "玄武区", CityID = 320100 },
                new District { DistrictID = 320106, DistrictName = "鼓楼区", CityID = 320100 },
                new District { DistrictID = 320508, DistrictName = "姑苏区", CityID = 320500 },
                new District { DistrictID = 320506, DistrictName = "吴中区", CityID = 320500 }
            };
            districts.ForEach(d => context.Districts.AddOrUpdate(x => x.DistrictID, d));
            context.SaveChanges();
        }
    }
}
