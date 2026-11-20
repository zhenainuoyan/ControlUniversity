﻿namespace ControlUniversity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCourseCoverImage : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Course", "CoverImageName", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Course", "CoverImageName");
        }
    }
}
