using Cafe.Areas.Admin.ViewModels;
using Cafe.DAL;
using Cafe.Models;
using Cafe.Utilities.Enums;
using Cafe.Utilities.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cafe.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ChefController : Controller
    {

        private readonly AppDbContext _context;
        public IWebHostEnvironment _env;
        public ChefController(AppDbContext appDbContext, IWebHostEnvironment env)
        {
            _context = appDbContext;
            _env = env;
        }
        public async Task<ActionResult> Index()
        {
            List<Worker> workers = await _context.Workers.ToListAsync();
            return View(workers);
        }
        public async Task<ActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<ActionResult> Create(CreateChefVM createChefVM)
        {
            Console.WriteLine(_env + " assets");
            if (!ModelState.IsValid)
            {
                return View(createChefVM);
            }

            if (!createChefVM.Image.ValidateFile("image/"))
            {
                ModelState.AddModelError("Photo", "Faylin tipi sekil olmalidir");
                return View();
            }

            if (!createChefVM.Image.ValidateSize(10, FileSize.MB))
            {
                ModelState.AddModelError("Photo", "Faylin olcusu maksimum 2mb olmalidir");
                return View();
            }

            Worker worker = new Worker()
            {
                Name = createChefVM.Name,
                Position = createChefVM.Category,
                ImageURL = await createChefVM.Image.CreateFile(_env.WebRootPath,"assets","images")
            };

            await _context.Workers.AddAsync(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null || id < 1)
            {
                return BadRequest();
            }
            Worker worker = await _context.Workers.FirstOrDefaultAsync(w => w.Id == id);

            if (worker == null)
            {
                return NotFound();
            }

            worker.ImageURL.DeleteFile(_env.WebRootPath, "assets", "images");
            _context.Workers.Remove(worker);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
