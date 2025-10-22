using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BusinessObjects.Models;
using DataAccessObjects;
using Microsoft.AspNetCore.Authorization;

namespace AnhTuanMVC.Controllers
{
    [Authorize]
    public class NewsArticlesController : Controller
    {
        private readonly FUNewsManagement _context;

        public NewsArticlesController(FUNewsManagement context)
        {
            _context = context;
        }
        [AllowAnonymous]
        // GET: NewsArticles
        public async Task<IActionResult> Index(string searchString)
        {
            // Lấy danh sách NewsArticles, bao gồm Category và CreatedBy
            var articles = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                // Search không phân biệt chữ hoa/chữ thường
                articles = articles.Where(n =>
                    EF.Functions.Like(n.NewsTitle, $"%{searchString}%") ||
                    EF.Functions.Like(n.NewsContent, $"%{searchString}%") ||
                    EF.Functions.Like(n.Category.CategoryName, $"%{searchString}%") ||
                    EF.Functions.Like(n.CreatedBy.AccountName, $"%{searchString}%"));
            }

            ViewBag.SearchString = searchString;
            ViewBag.Tags = _context.Tags.ToList(); // Ensure tags are always set for modal

            return View(await articles.ToListAsync());
        }
        [AllowAnonymous]
        // GET: NewsArticles/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsArticle = await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .FirstOrDefaultAsync(m => m.NewsArticleId == id);
            if (newsArticle == null)
            {
                return NotFound();
            }

            return View(newsArticle);
        }

        // GET: NewsArticles/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryDesciption");
            ViewData["CreatedById"] = new SelectList(_context.SystemAccounts, "AccountId", "AccountId");
            ViewBag.Tags = _context.Tags.ToList();
            return View();
        }

        // POST: NewsArticles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NewsArticleId,NewsTitle,Headline,CreatedDate,NewsContent,NewsSource,CategoryId,NewsStatus,CreatedById,UpdatedById,ModifiedDate")] NewsArticle newsArticle, int[] SelectedTagIds)
        {
            if (ModelState.IsValid)
            {
                _context.Add(newsArticle);
                // Add NewsTag relationships
                if (SelectedTagIds != null && SelectedTagIds.Length > 0)
                {
                    foreach (var tagId in SelectedTagIds)
                    {
                        _context.NewsTags.Add(new NewsTag { NewsArticleId = newsArticle.NewsArticleId, TagId = tagId });
                    }
                }
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryDesciption", newsArticle.CategoryId);
            ViewData["CreatedById"] = new SelectList(_context.SystemAccounts, "AccountId", "AccountId", newsArticle.CreatedById);
            ViewBag.Tags = _context.Tags.ToList();
            return View(newsArticle);
        }

        // GET: NewsArticles/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var newsArticle = await _context.NewsArticles
                .Include(n => n.Tags)
                .FirstOrDefaultAsync(n => n.NewsArticleId == id);
            if (newsArticle == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryDesciption", newsArticle.CategoryId);
            ViewData["CreatedById"] = new SelectList(_context.SystemAccounts, "AccountId", "AccountId", newsArticle.CreatedById);
            ViewBag.Tags = _context.Tags.ToList();
            return View(newsArticle);
        }

        // POST: NewsArticles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("NewsArticleId,NewsTitle,Headline,CreatedDate,NewsContent,NewsSource,CategoryId,NewsStatus,CreatedById,UpdatedById,ModifiedDate")] NewsArticle newsArticle, int[] SelectedTagIds)
        {
            if (id != newsArticle.NewsArticleId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(newsArticle);
                    // Update NewsTag relationships
                    var existingTags = _context.NewsTags.Where(nt => nt.NewsArticleId == newsArticle.NewsArticleId);
                    _context.NewsTags.RemoveRange(existingTags);
                    if (SelectedTagIds != null && SelectedTagIds.Length > 0)
                    {
                        foreach (var tagId in SelectedTagIds)
                        {
                            _context.NewsTags.Add(new NewsTag { NewsArticleId = newsArticle.NewsArticleId, TagId = tagId });
                        }
                    }
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsArticleExists(newsArticle.NewsArticleId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryDesciption", newsArticle.CategoryId);
            ViewData["CreatedById"] = new SelectList(_context.SystemAccounts, "AccountId", "AccountId", newsArticle.CreatedById);
            ViewBag.Tags = _context.Tags.ToList();
            return View(newsArticle);
        }

        // GET: NewsArticles/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var newsArticle = await _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .FirstOrDefaultAsync(m => m.NewsArticleId == id);
            if (newsArticle == null)
            {
                return NotFound();
            }

            return View(newsArticle);
        }

        // POST: NewsArticles/Delete/5
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var newsArticle = await _context.NewsArticles.FindAsync(id);
            if (newsArticle != null)
            {
                _context.NewsArticles.Remove(newsArticle);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // REPORT ACTIONS

        [Authorize(Roles = "Admin")]
        public IActionResult Report()
        {
            // Show date range form
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Report(DateTime? StartDate, DateTime? EndDate)
        {
            var query = _context.NewsArticles
                .Include(n => n.Category)
                .Include(n => n.CreatedBy)
                .AsQueryable();
            if (StartDate.HasValue)
            {
                query = query.Where(n => n.CreatedDate >= StartDate);
            }
            if (EndDate.HasValue)
            {
                query = query.Where(n => n.CreatedDate <= EndDate);
            }
            var result = await query.OrderByDescending(n => n.CreatedDate).ToListAsync();
            ViewBag.StartDate = StartDate;
            ViewBag.EndDate = EndDate;
            return View(result);
        }

        private bool NewsArticleExists(string id)
        {
            return _context.NewsArticles.Any(e => e.NewsArticleId == id);
        }
    }
}
