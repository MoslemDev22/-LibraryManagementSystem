
namespace LibraryManagementSystem.Migrations
{
    using System.Data.Entity.Migrations;

    public partial class AddBookCategories : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Name = c.String(nullable: false, maxLength: 100)
                })
                .PrimaryKey(t => t.Id);

            // ابتدا ستون را به صورت Nullable اضافه می‌کنیم
            AddColumn("dbo.Books", "CategoryId",
                c => c.Int(nullable: true));

            // ایجاد دسته‌بندی پیش‌فرض
            Sql(@"
                INSERT INTO dbo.Categories (Name)
                VALUES (N'بدون دسته‌بندی')
            ");

            // اتصال کتاب‌های قبلی به دسته‌بندی پیش‌فرض
            Sql(@"
                UPDATE dbo.Books
                SET CategoryId = (
                    SELECT TOP 1 Id
                    FROM dbo.Categories
                    WHERE Name = N'بدون دسته‌بندی'
                    ORDER BY Id
                )
            ");

            // اجباری کردن ارتباط
            AlterColumn("dbo.Books", "CategoryId",
                c => c.Int(nullable: false));

            CreateIndex("dbo.Books", "CategoryId");

            AddForeignKey(
                "dbo.Books",
                "CategoryId",
                "dbo.Categories",
                "Id",
                cascadeDelete: false
            );
        }

        public override void Down()
        {
            DropForeignKey("dbo.Books", "CategoryId", "dbo.Categories");
            DropIndex("dbo.Books", new[] { "CategoryId" });
            DropColumn("dbo.Books", "CategoryId");
            DropTable("dbo.Categories");
        }
    }
}
