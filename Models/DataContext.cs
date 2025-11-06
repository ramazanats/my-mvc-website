using Microsoft.EntityFrameworkCore;

namespace website.Models;

public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        //User Silinecek Yeni migration oluştur categorylerle skilleri viewcomponent ile al ekranda göster dinamik hale getir.
    }

    public DbSet<Project> Projects { get; set; }
    public DbSet<User> User { get; set; }

    public DbSet<SkillCategory> SkillCategories { get; set; }
    public DbSet<Skill> Skills { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Project>().HasData(
           new List<Project>
           {
                new Project{ProjectId=1,ProjeAd="Seyehat Rehber Sitesi(ASP.NET-C#)",ProjeAciklama="Tur ve Seyehat Rehberi web sitem için very tabanı , tablolar , tabloların ilişkilerini Microsoft SQL kullanarak oluşturdum. Visual Studio derleyicisi aracılığı ile MVC mimari deseninde arayüzler tasarladım , siteyi daha işlevsel hale getirmek için JavaScript web yazılım dilini kullandım ve arka plan kodlarını C# dilinde yazarak siteyi geliştirdim. Arayüz tasarlarken işlevsel ve kolay olması açısından css ve bootstrap kütüphanelerini kullandım.",ProjeLink=""},
                new Project{ProjectId=2,ProjeAd="Blog Websitem(React)",ProjeAciklama="Bu blog sitesini, JavaScript dilinin React kütüphanesini kullanarak tasarlayıp geliştirdim. Projeyi, useState, useEffect, useParams ve useSelector gibi React hook'larını kullanarak geliştirdim. Ayrıca, projede Redux, React Router, ReactDOM ve Material-UI (MUI) gibi React bağımlılıklarını kullanarak fonksiyonellik ve kullanıcı arayüzünü geliştirdim.",ProjeLink="https://github.com/ramazanats/Mywebsite"},
                new Project{ProjectId=3,ProjeAd="Meetingapp (ASP.NET Core - C# - Entity Framework)",ProjeAciklama="Bu uygulamada, kullanıcıların ad, soyad, telefon, e-posta ve katılım durumlarını belirten bir başvuru formu doldurmasını sağlıyorsun. Formda Kaydet ve Liste butonları bulunuyor. Liste butonuyla toplantıya katılım yapan kullanıcıların bilgileri listeleniyor ve admin yetkisine sahip kullanıcılar, bu katılımcıların detay bilgilerine erişebiliyor. Proje, toplantı katılımını kolayca yönetmeyi amaçlıyor",ProjeLink="https://github.com/ramazanats/MeetingApp"},
                new Project{ProjectId=4,ProjeAd="Blog Uygulaması (ASP.NET Core - C# - Entity Framework)",ProjeAciklama="Kendi geliştirdiğim Blog Uygulaması projesinde ASP.NET Core MVC ve Entity Framework Core kullanarak çok katmanlı mimari yapısını benimsedim. Microsoft SQL Server ile veri tabanı tasarımını oluşturdum ve tablolar arasındaki ilişkileri yönettim. Kullanıcıların üye olabildiği, giriş yapabildiği ve blog gönderileri paylaşabildiği bir sistem geliştirdim. Kimlik doğrulama için Identity ve Cookie-based authentication kullanarak güvenli bir login paneli oluşturdum. Post ekleme, yorum yapma ve yönetici paneli gibi işlevleri geliştirdim. Arayüzde Bootstrap ve CSS kullanarak kullanıcı dostu bir tasarım sundum.",ProjeLink="https://github.com/ramazanats/Blog-Uygulamasi"},
                new Project{ProjectId=5,ProjeAd="Yurt Otomasyon Projesi(C#)",ProjeAciklama="SQL Server kullanarak veritabanı oluşturdum. C# dilinde Visual Studio derleyicisi aracılığı ile projemi gerçekleştirdim.",ProjeLink=""},
                new Project{ProjectId=6,ProjeAd="Hastane Randevu Sistemi Otomasyon Projesi (C#)",ProjeAciklama="C# dilinde ve SQL veritabanı kullanarak projemi gerçekleştirdim",ProjeLink=""},
                new Project{ProjectId=7,ProjeAd="Döviz Çevirici",ProjeAciklama=" Bir API kullanarak USD'yi diğer dövizlere çeviren basit bir uygulama.",ProjeLink="https://github.com/ramazanats/Dolar-Uygulamasi"},
                new Project{ProjectId=8,ProjeAd="Hava Durumu Uygulaması",ProjeAciklama="Bir API’den gerçek zamanlı hava durumu verisi alarak hava durumu gösteren bir uygulama.",ProjeLink=""},
                new Project{ProjectId=9,ProjeAd="To-Do List",ProjeAciklama="Görevleri ekleyip, düzenleyip ve silmeye olanak tanıyan basit bir yapılacaklar listesi uygulaması.",ProjeLink="https://github.com/ramazanats/Todo-Uygulamas-"},

           }
       );


        modelBuilder.Entity<User>().HasData(
              new User { Id = 1, Username = "rmzats42", Password = "admin.123" }
        );

        modelBuilder.Entity<SkillCategory>().HasData(
            new List<SkillCategory>
            {

                new SkillCategory{Id=1,CategoryName="Teknik Bilgiler"},
                new SkillCategory{Id=2,CategoryName="Programlama Dilleri"},
                new SkillCategory{Id=3,CategoryName="Veri Tabanı"},
                new SkillCategory{Id=4,CategoryName="Ek Beceriler"}
            }

        );

        modelBuilder.Entity<Skill>().HasData(
            new List<Skill>
            {
                new Skill{Id=1,SkillName="OOP",SkillCategoryId=1},
                new Skill{Id=2,SkillName="Design Patterns",SkillCategoryId=1},
                new Skill{Id=3,SkillName="C#",SkillCategoryId=2},
                new Skill{Id=4,SkillName="C",SkillCategoryId=2},
                new Skill{Id=5,SkillName="JavaScript",SkillCategoryId=2},
                new Skill{Id=6,SkillName="React",SkillCategoryId=2},
                new Skill{Id=7,SkillName="React Native",SkillCategoryId=2},
                new Skill{Id=8,SkillName="ASP.NET Core",SkillCategoryId=2},
                new Skill{Id=9,SkillName="Entity Framework",SkillCategoryId=2},
                new Skill{Id=10,SkillName="MSSQL",SkillCategoryId=3},
                new Skill{Id=11,SkillName="MYSQL",SkillCategoryId=3},
                new Skill{Id=12,SkillName="Matlab",SkillCategoryId=4},
                new Skill{Id=13,SkillName="Fuzzy Logic",SkillCategoryId=4},
                new Skill{Id=14,SkillName="Visiual Studio Code",SkillCategoryId=4},
                new Skill{Id=15,SkillName="Visiual Studio",SkillCategoryId=4},
                new Skill{Id=16,SkillName="Ms Office Programs",SkillCategoryId=4},
            }


        );
    }
}