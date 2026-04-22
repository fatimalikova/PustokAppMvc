using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PustokApp.Data;
using PustokApp.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using PustokApp.Extentions;
using System.IO;

namespace PustokApp.Areas.Manage.Controllers
{
    [Area("Manage")]
    public class BookController : Controller
    {
        private readonly PustokAppDbContext _context;

        public BookController(PustokAppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books.Include(b => b.Author).ToListAsync();
            return View(books);
        }

        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookImages)
                .Include(b => b.BookTags).ThenInclude(bt => bt.Tag)
                .FirstOrDefaultAsync(b => b.Id == id.Value);
            if (book == null) return NotFound();
            return View(book);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Authors = await _context.Authors.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            // bind TagIds from form when checkboxes present
            if (Request.Form.ContainsKey("TagIds"))
            {
                var tagValues = Request.Form["TagIds"].ToArray();
                book.TagIds = tagValues.Where(v => Guid.TryParse(v, out _)).Select(Guid.Parse).ToList();
            }
            ViewBag.Authors = await _context.Authors.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();

            if (!ModelState.IsValid)
            {
                return View(book);
            }

            if(!_context.Authors.Any(a=>a.Id == book.AuthorId))
            {
                ModelState.AddModelError("AuthorId", "Selected author does not exist.");
                return View(book);
            }

            // ensure collections
            book.BookTags = book.BookTags ?? new System.Collections.Generic.List<BookTag>();
            book.BookImages = book.BookImages ?? new System.Collections.Generic.List<BookImage>();

            if(book.TagIds != null && book.TagIds.Any())
            {
                var validTagIds = _context.Tags.Select(t => t.Id).ToHashSet();
               foreach(var tagId in book.TagIds)
                {
                    if(!validTagIds.Contains(tagId))
                    {
                        ModelState.AddModelError("TagIds", "One or more selected tags do not exist.");
                        ViewBag.Authors = await _context.Authors.ToListAsync();
                        ViewBag.Tags = await _context.Tags.ToListAsync();
                        return View(book);
                    }
                    book.BookTags.Add(new BookTag { TagId = tagId });
                }
            }

            try
            {
                // Save main and hover images if provided
                if (book.MainImage != null)
                {
                    book.MainImageUrl = book.MainImage.SaveFile("assets/image/products");
                }
                if (book.HoverImage != null)
                {
                    book.HoverImageUrl = book.HoverImage.SaveFile("assets/image/products");
                }

                // Add book entity
                _context.Books.Add(book);

                if(book.Files != null && book.Files.Any())
                {
                    foreach (var f in book.Files)
                    {
                        book.BookImages.Add(new BookImage { Image = f.SaveFile("assets/image/products") });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the book: " + ex.Message);
                ViewBag.Authors = await _context.Authors.ToListAsync();
                ViewBag.Tags = await _context.Tags.ToListAsync();
                return View(book);
            }
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books.Include(b => b.BookTags).Include(b => b.BookImages).FirstOrDefaultAsync(b => b.Id == id.Value);
            if (book == null) return NotFound();
            ViewBag.Authors = await _context.Authors.ToListAsync();
            ViewBag.Tags = await _context.Tags.ToListAsync();
            // populate TagIds for checkboxes
            book.TagIds = book.BookTags?.Select(bt => bt.TagId).ToList() ?? new System.Collections.Generic.List<Guid>();
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Book model)
        {
            // ensure TagIds read from form
            if (Request.Form.ContainsKey("TagIds"))
            {
                var tagValues = Request.Form["TagIds"].ToArray();
                model.TagIds = tagValues.Where(v => Guid.TryParse(v, out _)).Select(Guid.Parse).ToList();
            }

            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                ViewBag.Authors = await _context.Authors.ToListAsync();
                ViewBag.Tags = await _context.Tags.ToListAsync();
                return View(model);
            }

            var book = await _context.Books.Include(b => b.BookTags).Include(b => b.BookImages).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();

            try
            {
                // handle main image replacement
                if (model.MainImage != null)
                {
                    if (!string.IsNullOrEmpty(book.MainImageUrl))
                    {
                        var old = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.MainImageUrl.TrimStart('~', '/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(old)) { try { System.IO.File.Delete(old); } catch { } }
                    }
                    book.MainImageUrl = model.MainImage.SaveFile("assets/image/products");
                }

                // handle hover image replacement
                if (model.HoverImage != null)
                {
                    if (!string.IsNullOrEmpty(book.HoverImageUrl))
                    {
                        var old = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", book.HoverImageUrl.TrimStart('~', '/').Replace('/', Path.DirectorySeparatorChar));
                        if (System.IO.File.Exists(old)) { try { System.IO.File.Delete(old); } catch { } }
                    }
                    book.HoverImageUrl = model.HoverImage.SaveFile("assets/image/products");
                }

                // add new additional images
                if (model.Files != null && model.Files.Any())
                {
                    foreach (var f in model.Files)
                    {
                        var fileName = f.SaveFile("assets/image/products");
                        var bi = new BookImage { Image = fileName, BookId = book.Id };
                        _context.Add(bi);
                    }
                }

                // update tags: remove existing and add new
                var existingTags = book.BookTags?.ToList() ?? new System.Collections.Generic.List<BookTag>();
                if (existingTags.Any())
                {
                    _context.BookTags.RemoveRange(existingTags);
                }
                if (model.TagIds != null && model.TagIds.Any())
                {
                    foreach (var tagId in model.TagIds)
                    {
                        _context.BookTags.Add(new BookTag { BookId = book.Id, TagId = tagId });
                    }
                }

                // update fields
                book.Name = model.Name;
                book.Description = model.Description;
                book.Price = model.Price;
                book.DiscountPercentage = model.DiscountPercentage;
                book.AuthorId = model.AuthorId;
                book.IsNew = model.IsNew;
                book.IsFeatured = model.IsFeatured;
                book.InStock = model.InStock;
                book.Code = model.Code;

                _context.Books.Update(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the book: " + ex.Message);
                ViewBag.Authors = await _context.Authors.ToListAsync();
                ViewBag.Tags = await _context.Tags.ToListAsync();
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books.Include(b => b.Author).FirstOrDefaultAsync(b => b.Id == id.Value);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}