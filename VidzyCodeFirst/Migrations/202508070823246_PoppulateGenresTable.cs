namespace VidzyCodeFirst.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class PoppulateGenresTable : DbMigration
    {
        public override void Up()
        {
            Sql("INSERT INTO Genres VALUES('Action')");
            Sql("INSERT INTO Genres VALUES('Horror')");
            Sql("INSERT INTO Genres VALUES('Thriller')");
            Sql("INSERT INTO Genres VALUES('Si-Fi')");
        }
        
        public override void Down()
        {
            Sql("DELETE FROM Genres WHERE Name IN ('Action', 'Horror', 'Thriller', 'Si-Fi')");
        }
    }
}
