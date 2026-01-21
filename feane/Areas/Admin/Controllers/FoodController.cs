using System.Threading.Tasks;
using feane.Context;
using feane.Helpers;
using feane.Models;
using feane.ViewModel.FoodViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace feane.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class FoodController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _enviroment;
        private readonly string _folderPath;

        public FoodController(AppDbContext context, IWebHostEnvironment enviroment)
        {
            _context = context;
            _enviroment = enviroment;
            _folderPath = Path.Combine(enviroment.WebRootPath, "images");
        }

        public async Task<IActionResult> Index()
        {
            var burgers = await _context.Foods
                                                .Select(x => new FoodGetVm
                                                {
                                                    Id = x.Id,
                                                    Title = x.Title,
                                                    Description = x.Description,
                                                    ImagePath = x.ImagePath,
                                                    Price = x.Price,
                                                    CategoryName = x.Category.Name
                                                })
                                                .ToListAsync();

            return View(burgers);
        }


        public async Task<IActionResult> Create()
        {
            await SendCategoryWihViewBag();

            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Create(FoodCreateVm vm)
        {
            await SendCategoryWihViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExisting = await _context.Categories.AnyAsync(x => x.Id == vm.CategoryId);

            if (!isExisting)
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            if (!vm.Image.CheckSize(2))
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            if (!vm.Image.CheckType())
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            string uniqueFileName = await vm.Image.SaveFileAsync(_folderPath);

            Food burger = new()
            {
                Title = vm.Title,
                Description = vm.Description,
                CategoryId = vm.CategoryId,
                ImagePath = uniqueFileName,
                Price = vm.Price
            };

            await _context.Foods.AddAsync(burger);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }


        public async Task<IActionResult> Delete(int id)
        {
            var burger = await _context.Foods.FindAsync(id);

            if (burger is null)
                return NotFound();

            _context.Foods.Remove(burger);
            await _context.SaveChangesAsync();

            string path = Path.Combine(_folderPath, burger.ImagePath);
            ExtensionMethod.DeleteFile(path);

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Update(int id)
        {
            await SendCategoryWihViewBag();

            var burger = await _context.Foods
                                                .Select(x=> new FoodUpdateVm
                                                {
                                                    Id = x.Id,
                                                    Title = x.Title,
                                                    Description = x.Description,
                                                    Price = x.Price,
                                                    CategoryId = x.CategoryId
                                                })
                                                .FirstOrDefaultAsync(x => x.Id == id);

            return View(burger);

        }

        [HttpPost]
        public async Task<IActionResult> Update(FoodUpdateVm vm)
        {
            await SendCategoryWihViewBag();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var isExisting = await _context.Foods.AnyAsync(x => x.CategoryId == vm.CategoryId);

            if (!isExisting)
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            if (!vm.Image?.CheckSize(2) ?? false)
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            if (!vm.Image?.CheckType() ?? false)
            {
                ModelState.AddModelError("", "Bele bir categoryID movcud deil.");
                return View();
            }

            var existingBurger = await _context.Foods.FindAsync(vm.Id);

            if (existingBurger is null)
                return NotFound();

            if(vm.Image is { })
            {
                string path = Path.Combine(_folderPath, existingBurger.ImagePath);

                ExtensionMethod.DeleteFile(path);

                string uniqueFileName = await vm.Image.SaveFileAsync(_folderPath);

                existingBurger.ImagePath = uniqueFileName;

            }

            existingBurger.Price = vm.Price;
            existingBurger.Description = vm.Description;
            existingBurger.Title = vm.Title;
            existingBurger.CategoryId = vm.CategoryId;

            _context.Foods.Update(existingBurger);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");


        }


        private async Task SendCategoryWihViewBag()
        {
            var categories = await _context.Categories.ToListAsync();

            ViewBag.Categories = categories;
        }
    }
}
