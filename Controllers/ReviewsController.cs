using CineScope.Data;
using CineScope.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CineScope.Controllers
{
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Reviews/MovieReviews/5
        public IActionResult MovieReviews(int? movieId)
        {
            if (movieId == null) return NotFound();

            var movie = _context.Movies.Include(m => m.Reviews).ThenInclude(r => r.User).FirstOrDefault(m => m.Id == movieId);
            if (movie == null) return NotFound();

            ViewBag.MovieId = movieId;
            ViewBag.MovieTitle = movie.Title;
            return View(movie.Reviews.OrderByDescending(r => r.CreatedAt).ToList());
        }

        // GET: Reviews/Create
        [Authorize]
        public IActionResult Create(int movieId)
        {
            if (_context.Movies.Find(movieId) == null) return NotFound();
            ViewBag.MovieId = movieId;
            return View();
        }

        // POST: Reviews/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(int movieId, ReviewModel review)
        {
            var movie = _context.Movies.Find(movieId);
            if (movie == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Unauthorized();

            review.MovieId = movieId;
            review.UserId = user.Id;
            review.CreatedAt = DateTime.UtcNow;

            if (ModelState.IsValid)
            {
                _context.Add(review);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MovieReviews), new { movieId = movieId });
            }
            else
            {
                // Get all errors with their property names
                var errors = ModelState
                    .Where(x => x.Value?.Errors.Count > 0)
                    .Select(x => new
                    {
                        Key = x.Key,
                        Errors = x.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    })
                    .ToArray();

                foreach (var error in errors)
                {
                    Console.WriteLine($"{error.Key}: {string.Join(", ", error.Errors ?? [])}");
                }
            }

            ViewBag.MovieId = movieId;
            return View(review);
        }

        // GET: Reviews/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var review = await _context.Reviews.Include(r => r.User).FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var isAdmin = User.IsInRole("Admin");

            if (review.UserId != user?.Id && !isAdmin)
                return Forbid();

            ViewBag.MovieId = review.MovieId;
            return View(review);
        }

        // POST: Reviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, ReviewModel review)
        {
            if (id != review.Id) return NotFound();

            var existingReview = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (existingReview == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var isAdmin = User.IsInRole("Admin");

            if (existingReview.UserId != user?.Id && !isAdmin)
                return Forbid();

            existingReview.Content = review.Content;
            existingReview.Rating = review.Rating;

            try
            {
                _context.Update(existingReview);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReviewExists(review.Id)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(MovieReviews), new { movieId = existingReview.MovieId });
        }

        // POST: Reviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (review == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var isAdmin = User.IsInRole("Admin");

            if (review.UserId != user?.Id && !isAdmin)
                return Forbid();

            int movieId = review.MovieId;
            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MovieReviews), new { movieId = movieId });
        }

        private bool ReviewExists(int id)
        {
            return _context.Reviews.Any(e => e.Id == id);
        }
    }
}
