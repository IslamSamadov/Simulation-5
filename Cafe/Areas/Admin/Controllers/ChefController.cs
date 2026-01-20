using Cafe.DAL;
using Cafe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ChefController : Controller
    {

        private readonly AppDbContext _context;
        public ChefController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<ActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.Include(c => c.Position).ToListAsync();
            return View(workers);
        }
        public async Task<ActionResult> Create()
        {
            List<Job> jobs = await _context.Positions.ToListAsync();
            return View(jobs);
        }
    }
}
