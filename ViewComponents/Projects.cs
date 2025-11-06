using Microsoft.AspNetCore.Mvc;
using website.Models;

namespace website.ViewComponents;


public class Projects : ViewComponent
{
    private readonly DataContext _context;

    public Projects(DataContext context)
    {
        _context = context;
    }
    public IViewComponentResult Invoke()
    {
        return View(_context.Projects.ToList());
    }


}