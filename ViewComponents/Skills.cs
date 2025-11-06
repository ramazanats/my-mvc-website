using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using website.Models;

namespace website.ViewComponents;

public class Skills : ViewComponent
{
    private readonly DataContext _context;
    public Skills(DataContext context)
    {
        _context = context;
    }
    public IViewComponentResult Invoke()
    {
        var data = _context.SkillCategories.Include(i => i.Skills).ToList();
        return View(data);
    }
}