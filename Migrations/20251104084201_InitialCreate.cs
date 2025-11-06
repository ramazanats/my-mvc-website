using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace website.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    ProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProjeAd = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProjeAciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProjeLink = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.ProjectId);
                });

            migrationBuilder.CreateTable(
                name: "SkillCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Skills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SkillName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SkillCategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Skills", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Skills_SkillCategories_SkillCategoryId",
                        column: x => x.SkillCategoryId,
                        principalTable: "SkillCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Projects",
                columns: new[] { "ProjectId", "ProjeAciklama", "ProjeAd", "ProjeLink" },
                values: new object[,]
                {
                    { 1, "Tur ve Seyehat Rehberi web sitem için very tabanı , tablolar , tabloların ilişkilerini Microsoft SQL kullanarak oluşturdum. Visual Studio derleyicisi aracılığı ile MVC mimari deseninde arayüzler tasarladım , siteyi daha işlevsel hale getirmek için JavaScript web yazılım dilini kullandım ve arka plan kodlarını C# dilinde yazarak siteyi geliştirdim. Arayüz tasarlarken işlevsel ve kolay olması açısından css ve bootstrap kütüphanelerini kullandım.", "Seyehat Rehber Sitesi(ASP.NET-C#)", "" },
                    { 2, "Bu blog sitesini, JavaScript dilinin React kütüphanesini kullanarak tasarlayıp geliştirdim. Projeyi, useState, useEffect, useParams ve useSelector gibi React hook'larını kullanarak geliştirdim. Ayrıca, projede Redux, React Router, ReactDOM ve Material-UI (MUI) gibi React bağımlılıklarını kullanarak fonksiyonellik ve kullanıcı arayüzünü geliştirdim.", "Blog Websitem(React)", "https://github.com/ramazanats/Mywebsite" },
                    { 3, "Bu uygulamada, kullanıcıların ad, soyad, telefon, e-posta ve katılım durumlarını belirten bir başvuru formu doldurmasını sağlıyorsun. Formda Kaydet ve Liste butonları bulunuyor. Liste butonuyla toplantıya katılım yapan kullanıcıların bilgileri listeleniyor ve admin yetkisine sahip kullanıcılar, bu katılımcıların detay bilgilerine erişebiliyor. Proje, toplantı katılımını kolayca yönetmeyi amaçlıyor", "Meetingapp (ASP.NET Core - C# - Entity Framework)", "https://github.com/ramazanats/MeetingApp" },
                    { 4, "Kendi geliştirdiğim Blog Uygulaması projesinde ASP.NET Core MVC ve Entity Framework Core kullanarak çok katmanlı mimari yapısını benimsedim. Microsoft SQL Server ile veri tabanı tasarımını oluşturdum ve tablolar arasındaki ilişkileri yönettim. Kullanıcıların üye olabildiği, giriş yapabildiği ve blog gönderileri paylaşabildiği bir sistem geliştirdim. Kimlik doğrulama için Identity ve Cookie-based authentication kullanarak güvenli bir login paneli oluşturdum. Post ekleme, yorum yapma ve yönetici paneli gibi işlevleri geliştirdim. Arayüzde Bootstrap ve CSS kullanarak kullanıcı dostu bir tasarım sundum.", "Blog Uygulaması (ASP.NET Core - C# - Entity Framework)", "https://github.com/ramazanats/Blog-Uygulamasi" },
                    { 5, "SQL Server kullanarak veritabanı oluşturdum. C# dilinde Visual Studio derleyicisi aracılığı ile projemi gerçekleştirdim.", "Yurt Otomasyon Projesi(C#)", "" },
                    { 6, "C# dilinde ve SQL veritabanı kullanarak projemi gerçekleştirdim", "Hastane Randevu Sistemi Otomasyon Projesi (C#)", "" },
                    { 7, " Bir API kullanarak USD'yi diğer dövizlere çeviren basit bir uygulama.", "Döviz Çevirici", "https://github.com/ramazanats/Dolar-Uygulamasi" },
                    { 8, "Bir API’den gerçek zamanlı hava durumu verisi alarak hava durumu gösteren bir uygulama.", "Hava Durumu Uygulaması", "" },
                    { 9, "Görevleri ekleyip, düzenleyip ve silmeye olanak tanıyan basit bir yapılacaklar listesi uygulaması.", "To-Do List", "https://github.com/ramazanats/Todo-Uygulamas-" }
                });

            migrationBuilder.InsertData(
                table: "SkillCategories",
                columns: new[] { "Id", "CategoryName" },
                values: new object[,]
                {
                    { 1, "Teknik Bilgiler" },
                    { 2, "Programlama Dilleri" },
                    { 3, "Veri Tabanı" },
                    { 4, "Ek Beceriler" }
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "Password", "Username" },
                values: new object[] { 1, "admin.123", "rmzats42" });

            migrationBuilder.InsertData(
                table: "Skills",
                columns: new[] { "Id", "SkillCategoryId", "SkillName" },
                values: new object[,]
                {
                    { 1, 1, "OOP" },
                    { 2, 1, "Design Patterns" },
                    { 3, 2, "C#" },
                    { 4, 2, "C" },
                    { 5, 2, "JavaScript" },
                    { 6, 2, "React" },
                    { 7, 2, "React Native" },
                    { 8, 2, "ASP.NET Core" },
                    { 9, 2, "Entity Framework" },
                    { 10, 3, "MSSQL" },
                    { 11, 3, "MYSQL" },
                    { 12, 4, "Matlab" },
                    { 13, 4, "Fuzzy Logic" },
                    { 14, 4, "Visiual Studio Code" },
                    { 15, 4, "Visiual Studio" },
                    { 16, 4, "Ms Office Programs" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Skills_SkillCategoryId",
                table: "Skills",
                column: "SkillCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Projects");

            migrationBuilder.DropTable(
                name: "Skills");

            migrationBuilder.DropTable(
                name: "User");

            migrationBuilder.DropTable(
                name: "SkillCategories");
        }
    }
}
