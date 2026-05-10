using AdminTaskk.DAL;
using AdminTaskk.Models;
using AdminTaskk.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AdminTaskk.Controllers
{
    public class HomeController : Controller

    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            List<Project> projects = _context.Projects.ToList();
            HomeVM vm = new HomeVM
            {
                Projects = projects
            };
            return View(vm);
        }
    }
}
