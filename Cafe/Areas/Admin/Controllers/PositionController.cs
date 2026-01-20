using Cafe.DAL;
using Cafe.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PositionController : Controller
    {
        private readonly AppDbContext _context;
        public PositionController(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }
        public async Task<ActionResult> Index()
        {
            List<Job> jobs = await _context.Positions.ToListAsync();
            return View(jobs);
        }
        public IActionResult Create()
        {
            return View();
        }
    }
}
