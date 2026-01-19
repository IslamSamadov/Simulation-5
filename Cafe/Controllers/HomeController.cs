using System.Diagnostics;
using Cafe.DAL;
using Cafe.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext appDbContext;
        public HomeController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public async Task<ActionResult> Index()
        {
            List<Worker> workers = await appDbContext.Workers.Include(w => w.Position).ToListAsync();
            return View(workers);
        }
    }
}
