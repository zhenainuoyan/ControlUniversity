namespace ControlUniversity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCourseScheduleFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Course", "DayOfWeek", c => c.Int(nullable: false));
            AddColumn("dbo.Course", "TimeSlot", c => c.Int(nullable: false));
            AddColumn("dbo.Course", "Classroom", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Course", "Classroom");
            DropColumn("dbo.Course", "TimeSlot");
            DropColumn("dbo.Course", "DayOfWeek");
        }
    }
}
