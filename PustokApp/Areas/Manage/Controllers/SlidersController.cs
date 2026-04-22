using Microsoft.AspNetCore.Mvc;
using PustokApp.Data;
using PustokApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using PustokApp.Extentions;

namespace PustokApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class SlidersController : Controller
    {
        private readonly PustokAppDbContext _context;

        public SlidersController(PustokAppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var sliders = await _context.Sliders.ToListAsync();
            return View(sliders);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Slider slider)
        {
            if (!ModelState.IsValid)
            {
                return View(slider);
            }

            if (slider.File == null)
            {
                ModelState.AddModelError("File", "Please select an image file.");
                return View(slider);
            }

            var file = slider.File;
            //if (!file.IsImage())
            //{
            //    ModelState.AddModelError("File", "Please select a valid image file.");
            //    return View(slider);
            //}
            //if (!file.IsValidSize(2))
            //{
            //    ModelState.AddModelError("File", "File size must be less than 2MB.");
            //    return View(slider);
            //}


            var newSlider = new Slider
            {
                Title = slider.Title,
                Description = slider.Description,
                ButtonText = slider.ButtonText,
                ButtonUrl = slider.ButtonUrl,
                ImageUrl = file.SaveFile(@"wwwroot/assets/image/bg-images/")
            };

            _context.Sliders.Add(newSlider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Manage/Sliders/Edit/{id}
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
                return NotFound();

            var slider = await _context.Sliders.FindAsync(id.Value);
            if (slider == null)
                return NotFound();

            return View(slider);
        }

        // POST: Manage/Sliders/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Slider slider)
        {
            if (id != slider.Id)
                return BadRequest();

            var existSlider = await _context.Sliders.FindAsync(id);
            if (existSlider == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                return View(slider);
            }

            // If a new file was uploaded, validate and replace the image
            if (slider.File != null && slider.File.Length > 0)
            {
                var file = slider.File;
                //if (!file.IsImage())
                //{
                //    ModelState.AddModelError("File", "Please select a valid image file.");
                //    return View(slider);
                //}
                //if (file.IsValidSize(2))
                //{
                //    ModelState.AddModelError("File", "File size must be less than 2MB.");
                //    return View(slider);
                //}



                // delete old file if exists
                if (!string.IsNullOrEmpty(existSlider.ImageUrl))
                {
                    string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/image/bg-images", existSlider.ImageUrl);
                    if (System.IO.File.Exists(oldPath))
                    {
                        try { System.IO.File.Delete(oldPath); } catch { /* ignore */ }
                    }
                }


                existSlider.ImageUrl = file.SaveFile(@"wwwroot/assets/image/bg-images/");
            }

            existSlider.Title = slider.Title;
            existSlider.Description = slider.Description;
            existSlider.ButtonText = slider.ButtonText;
            existSlider.ButtonUrl = slider.ButtonUrl;

            _context.Sliders.Update(existSlider);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Manage/Sliders/Details/{id}
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var slider = await _context.Sliders.FindAsync(id.Value);
            if (slider == null) return NotFound();
            return View(slider);
        }

        // GET: Manage/Sliders/Delete/{id}
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
                return NotFound();

            var slider = await _context.Sliders.FindAsync(id.Value);
            if (slider == null)
                return NotFound();

            return View(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            var slider = await _context.Sliders.FindAsync(id);
            if (slider == null)
            {
                TempData["Error"] = "Requested slider was not found.";
                return RedirectToAction(nameof(Index));
            }

            // delete image file
            if (!string.IsNullOrEmpty(slider.ImageUrl))
            {
                string oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/assets/image/bg-images", slider.ImageUrl);
                if (System.IO.File.Exists(oldPath))
                {
                    try { System.IO.File.Delete(oldPath); } catch { /* ignore */ }
                }
            }

            _context.Sliders.Remove(slider);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
