using ESTG_Movies_Social_Network.Models;
using ESTG_Movies_Social_Network.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESTG_Movies_Social_Network.Controllers;

public class MovieDetailsController : Controller
{
    private readonly MoviesSocialNetworkDbContext dbContext;
    private readonly TmdbService tmdb;

    public MovieDetailsController(MoviesSocialNetworkDbContext dbContext, TmdbService tmdb)
    {
        this.dbContext = dbContext;
        this.tmdb = tmdb;
    }

    [HttpGet]
    public async Task<IActionResult> IndexMoviesDetails(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        var movie = await tmdb.GetMovieAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        ViewData["MovieDetails"] = movie;
        ViewData["MoviesTrailer"] = await tmdb.GetTrailersAsync(id);
        var reviews = dbContext.Comments.AsNoTracking()
            .Where(c => c.TmdbMovieId == id && c.Rating.HasValue);
        ViewData["AvgRating"] = await reviews.AverageAsync(c => (double?)c.Rating);
        ViewData["MovieReviews"] = await reviews.OrderByDescending(c => c.CreatedDate).FirstOrDefaultAsync();
        ViewData["MovieDiscussion"] = await dbContext.Discussions.AsNoTracking()
            .Where(d => d.TmdbMovieId == id && d.DiscussionIdFk == null)
            .OrderByDescending(d => d.CreatedDate).FirstOrDefaultAsync();

        var userName = User.Identity?.Name;
        ViewData["UserLists"] = string.IsNullOrEmpty(userName)
            ? new System.Collections.Generic.List<ESTG_Movies_Social_Network.Models.List>()
            : await dbContext.Lists.AsNoTracking().Where(l => l.UserName == userName).ToListAsync();

        return View();
    }

    [HttpGet]
    public async Task<IActionResult> IndexReviews(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        var reviews = await dbContext.Comments.AsNoTracking()
            .Where(c => c.TmdbMovieId == id && c.Rating.HasValue)
            .OrderByDescending(c => c.CreatedDate).ToListAsync();
        ViewData["MovieId"] = id;
        return View(reviews);
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateReview(int movieId, string? commentText, int rating)
    {
        if (movieId <= 0)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(commentText) || rating < 1 || rating > 5)
        {
            TempData["Error"] = "Enter a review and select a rating between 1 and 5.";
            return RedirectToAction(nameof(IndexMoviesDetails), new { id = movieId });
        }

        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return Challenge();
        }

        dbContext.Comments.Add(new Comment
        {
            TmdbMovieId = movieId,
            UserName = userName,
            CommentText = commentText.Trim(),
            CreatedDate = DateTime.Now,
            Rating = rating
        });
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(IndexMoviesDetails), new { id = movieId });
    }

    [HttpGet]
    public async Task<IActionResult> IndexDiscussion(int id)
    {
        if (id <= 0)
        {
            return NotFound();
        }

        var movie = await tmdb.GetMovieAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        var discussions = await dbContext.Discussions.AsNoTracking()
            .Where(d => d.TmdbMovieId == id)
            .OrderBy(d => d.CreatedDate).ThenBy(d => d.DiscussionId)
            .ToListAsync();
        var roots = discussions.Where(d => d.DiscussionIdFk == null);
        var replies = discussions.Where(d => d.DiscussionIdFk != null);
        return View(Tuple.Create(movie, roots, replies));
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDiscussion(int id, string? discussionText, int? parentDiscussionId)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(discussionText))
        {
            TempData["Error"] = "Enter a discussion message.";
            return RedirectToAction(nameof(IndexDiscussion), new { id });
        }

        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return Challenge();
        }

        if (parentDiscussionId.HasValue && !await dbContext.Discussions.AnyAsync(d =>
            d.DiscussionId == parentDiscussionId.Value && d.TmdbMovieId == id))
        {
            return NotFound();
        }

        dbContext.Discussions.Add(new Discussion
        {
            TmdbMovieId = id,
            UserName = userName,
            DiscussionText = discussionText.Trim(),
            CreatedDate = DateTime.Now,
            DiscussionIdFk = parentDiscussionId
        });
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(IndexDiscussion), new { id });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToList(int movieId, int selectedListId)
    {
        if (movieId <= 0)
        {
            return BadRequest();
        }

        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return Challenge();
        }

        var list = await dbContext.Lists.FirstOrDefaultAsync(l =>
            l.ListId == selectedListId && l.UserName == userName);
        if (list == null)
        {
            TempData["Error"] = "Select one of your lists.";
            return RedirectToAction(nameof(IndexMoviesDetails), new { id = movieId });
        }

        if (await dbContext.MoviesLists.AnyAsync(m => m.ListIdFk == selectedListId && m.TmdbMovieId == movieId))
        {
            TempData["Error"] = "This movie is already in the list.";
        }
        else
        {
            dbContext.MoviesLists.Add(new MoviesList
            {
                TmdbMovieId = movieId,
                ListIdFk = selectedListId,
                UserName = userName
            });
            await dbContext.SaveChangesAsync();
        }

        return RedirectToAction(nameof(IndexMoviesDetails), new { id = movieId });
    }
}
