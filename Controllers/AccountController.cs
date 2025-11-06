using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;
using website.Models;
using website.ViewComponents;

namespace website.Controllers
{
    public class AccountController : Controller
    {
        private readonly DataContext _dataContext;
        public AccountController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        public IActionResult Create()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login");
            }

            return View();
        }

        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Username") != null)
            {
                return RedirectToAction("Create", "Account");
            }

            return View();
        }
        [HttpPost]
        public IActionResult Login(UserLoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _dataContext.User.FirstOrDefault(i => i.Username == model.Username);
                if (user == null)
                {
                    ModelState.AddModelError("", "Kullanıcı Adı Yanlış");
                    return View(model);

                }
                else
                {
                    if (user.Password == model.Password)
                    {
                        HttpContext.Session.SetString("Username", user.Username);

                        return RedirectToAction("Create", "Account");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Şifreniz Yanlış");
                        return View(model);
                    }

                }
            }
            return View(model);
        }
        [HttpPost]
        public IActionResult Create(ProjectAddModel model)
        {

            var proje = new Project { ProjeAd = model.ProjeAd, ProjeAciklama = model.ProjeAciklama, ProjeLink = model.ProjeLink };
            if (proje != null)
            {
                _dataContext.Projects.Add(proje);
                _dataContext.SaveChanges();
                return RedirectToAction("Index", "Home");

            }

            return View(model);
        }

        public IActionResult List()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Username")))
            {
                return RedirectToAction("Login");
            }
            var projects = _dataContext.Projects.Select(i => new ProjectListModel
            {
                Id = i.ProjectId,
                ProjeAd = i.ProjeAd!
            }).ToList();
            return View(projects);

        }

        public IActionResult Delete(int id)
        {

            var proje = _dataContext.Projects.FirstOrDefault(i => i.ProjectId == id);
            if (proje != null)
            {
                _dataContext.Remove(proje);
                _dataContext.SaveChanges();
                return RedirectToAction("List", "Account");
            }
            return View();
        }

        public IActionResult Quite()
        {
            HttpContext.Session.Remove("Username");
            return RedirectToAction("Login", "Account");
        }

        //Skills


        public IActionResult SkillList()
        {
            var skills = _dataContext.Skills.Include(i => i.SkillCategory).ToList();
            return View(skills);

        }

        [HttpGet]
        public IActionResult SkillAdd()
        {
            ViewBag.Categories = _dataContext.SkillCategories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult SkillAdd(SkillAddModel model)
        {

            if (ModelState.IsValid)
            {
                var entity = new Skill { SkillName = model.SkillName, SkillCategoryId = (int)model.SkillCategoryId! };

                _dataContext.Skills.Add(entity);
                _dataContext.SaveChanges();
                return RedirectToAction("SkillList");
            }

            ViewBag.Categories = _dataContext.SkillCategories.ToList();
            return View(model);
        }

        public IActionResult SkillDelete(int id)
        {
            var entity = _dataContext.Skills.FirstOrDefault(i => i.Id == id);
            _dataContext.Skills.Remove(entity!);
            _dataContext.SaveChanges();
            return RedirectToAction("SkillList");
        }


        public IActionResult CategoryList()
        {
            var entites = _dataContext.SkillCategories.ToList();
            return View(entites);
        }

        public IActionResult CategoryCreate()
        {
            return View();
        }


        [HttpPost]
        public IActionResult CategoryCreate(CategoryAddModel model)
        {
            if (ModelState.IsValid)
            {

                var entity = new SkillCategory { CategoryName = model.CategoryName };
                _dataContext.SkillCategories.Add(entity);
                _dataContext.SaveChanges();
                return RedirectToAction("CategoryList");
            }
            return View(model);
        }

        public IActionResult CategoryDelete(int id)
        {
            var entity = _dataContext.SkillCategories.FirstOrDefault(i => i.Id == id);
            _dataContext.SkillCategories.Remove(entity!);
            _dataContext.SaveChanges();
            return RedirectToAction("CategoryList");
        }
    }

}