using AdminTaskk.DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdminTaskk.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProjectController:Controller
    {
        private readonly AppDbContext _context; 
        public ProjectController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var projects = _context.Projects.ToList();
            return View(projects);
        }
    }
}
