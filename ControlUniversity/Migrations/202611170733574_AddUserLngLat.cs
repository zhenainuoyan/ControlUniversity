namespace ControlUniversity.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddUserLngLat : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.tb_user", "Lng", c => c.Double());
            AddColumn("dbo.tb_user", "Lat", c => c.Double());
        }
        
        public override void Down()
        {
            DropColumn("dbo.tb_user", "Lat");
            DropColumn("dbo.tb_user", "Lng");
        }
    }
}
