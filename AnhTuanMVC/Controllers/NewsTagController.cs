using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DataAccessObjects;
using BusinessObjects.Models;
using Microsoft.AspNetCore.Authorization;

namespace AnhTuanMVC.Controllers
{
    [Authorize]
    public class NewsTagController : Controller
    {
        private readonly FUNewsManagement _context;

        public NewsTagController(FUNewsManagement context)
        {
            _context = context;
        }

        // GET: NewsTag
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var list = await _context.NewsTags
                .Include(nt => nt.NewsArticle)
                .Include(nt => nt.Tag)
                .ToListAsync();

            return View(list);
        }

        // GET: NewsTag/Details
        [AllowAnonymous]
        public async Task<IActionResult> Details(string newsArticleId, int tagId)
        {
            if (string.IsNullOrEmpty(newsArticleId))
                return NotFound();

            var newsTag = await _context.NewsTags
                .Include(nt => nt.NewsArticle)
                .Include(nt => nt.Tag)
                .FirstOrDefaultAsync(m => m.NewsArticleId == newsArticleId && m.TagId == tagId);

            if (newsTag == null)
                return NotFound();

            return View(newsTag);
        }

        // GET: NewsTag/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["NewsArticleId"] = new SelectList(_context.NewsArticles, "NewsArticleId", "NewsTitle");
            ViewData["TagId"] = new SelectList(_context.Tags, "TagId", "TagName");
            return View();
        }

        // POST: NewsTag/Create
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NewsArticleId,TagId")] NewsTag newsTag)
        {
            if (ModelState.IsValid)
            {
                bool exists = await _context.NewsTags
                    .AnyAsync(x => x.NewsArticleId == newsTag.NewsArticleId && x.TagId == newsTag.TagId);

                if (exists)
                {
                    ModelState.AddModelError("", "This NewsTag already exists.");
                }
                else
                {
                    _context.NewsTags.Add(newsTag);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["NewsArticleId"] = new SelectList(_context.NewsArticles, "NewsArticleId", "NewsTitle", newsTag.NewsArticleId);
            ViewData["TagId"] = new SelectList(_context.Tags, "TagId", "TagName", newsTag.TagId);
            return View(newsTag);
        }

        // GET: NewsTag/Edit
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(string newsArticleId, int tagId)
        {
            if (string.IsNullOrEmpty(newsArticleId))
                return NotFound();

            var newsTag = await _context.NewsTags.FindAsync(newsArticleId, tagId);
            if (newsTag == null)
                return NotFound();

            ViewData["NewsArticleId"] = new SelectList(_context.NewsArticles, "NewsArticleId", "NewsTitle", newsTag.NewsArticleId);
            ViewData["TagId"] = new SelectList(_context.Tags, "TagId", "TagName", newsTag.TagId);
            return View(newsTag);
        }

        // POST: NewsTag/Edit
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string newsArticleId, int tagId, [Bind("NewsArticleId,TagId")] NewsTag newsTag)
        {
            if (newsArticleId != newsTag.NewsArticleId || tagId != newsTag.TagId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(newsTag);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NewsTagExists(newsTag.NewsArticleId, newsTag.TagId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["NewsArticleId"] = new SelectList(_context.NewsArticles, "NewsArticleId", "NewsTitle", newsTag.NewsArticleId);
            ViewData["TagId"] = new SelectList(_context.Tags, "TagId", "TagName", newsTag.TagId);
            return View(newsTag);
        }

        // GET: NewsTag/Delete
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(string newsArticleId, int tagId)
        {
            if (string.IsNullOrEmpty(newsArticleId))
                return NotFound();

            var newsTag = await _context.NewsTags
                .Include(nt => nt.NewsArticle)
                .Include(nt => nt.Tag)
                .FirstOrDefaultAsync(m => m.NewsArticleId == newsArticleId && m.TagId == tagId);

            if (newsTag == null)
                return NotFound();

            return View(newsTag);
        }

        // POST: NewsTag/Delete
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string newsArticleId, int tagId)
        {
            var newsTag = await _context.NewsTags.FindAsync(newsArticleId, tagId);
            if (newsTag != null)
            {
                _context.NewsTags.Remove(newsTag);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool NewsTagExists(string newsArticleId, int tagId)
        {
            return _context.NewsTags.Any(e => e.NewsArticleId == newsArticleId && e.TagId == tagId);
        }
    }
}
