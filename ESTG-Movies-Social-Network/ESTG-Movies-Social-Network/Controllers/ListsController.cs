using ESTG_Movies_Social_Network.Models;
using ESTG_Movies_Social_Network.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MovieList = ESTG_Movies_Social_Network.Models.List;

namespace ESTG_Movies_Social_Network.Controllers;

[Authorize]
public class ListsController : Controller
{
    private readonly MoviesSocialNetworkDbContext dbContext;
    private readonly TmdbService tmdb;

    public ListsController(MoviesSocialNetworkDbContext dbContext, TmdbService tmdb)
    {
        this.dbContext = dbContext;
        this.tmdb = tmdb;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return Challenge();
        }

        var lists = await dbContext.Lists.AsNoTracking()
            .Where(l => l.UserName == userName)
            .ToListAsync();
        return View(lists);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ListName,IsPublic")] MovieList list)
    {
        var userName = User.Identity?.Name;
        if (string.IsNullOrEmpty(userName))
        {
            return Challenge();
        }

        if (string.IsNullOrWhiteSpace(list.ListName) || list.ListName.Trim().Length > 25)
        {
            ModelState.AddModelError(nameof(list.ListName), "Enter a list name of up to 25 characters.");
            return View(list);
        }

        list.ListName = list.ListName.Trim();
        list.UserName = userName;
        dbContext.Lists.Add(list);
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var list = await FindOwnedList(id);
        return list == null ? NotFound() : View(list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ListName,IsPublic")] MovieList input)
    {
        var list = await FindOwnedList(id);
        if (list == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(input.ListName) || input.ListName.Trim().Length > 25)
        {
            ModelState.AddModelError(nameof(input.ListName), "Enter a list name of up to 25 characters.");
            return View(list);
        }

        list.ListName = input.ListName.Trim();
        list.IsPublic = input.IsPublic;
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var list = await FindOwnedList(id);
        return list == null ? NotFound() : View(list);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var list = await dbContext.Lists.Include(l => l.MoviesLists)
            .FirstOrDefaultAsync(l => l.ListId == id && l.UserName == User.Identity!.Name);
        if (list == null || string.IsNullOrEmpty(User.Identity?.Name))
        {
            return NotFound();
        }

        dbContext.MoviesLists.RemoveRange(list.MoviesLists);
        dbContext.Lists.Remove(list);
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Public()
    {
        var lists = await dbContext.Lists.AsNoTracking()
            .Where(l => l.IsPublic)
            .OrderBy(l => l.ListName)
            .ThenBy(l => l.ListId)
            .ToListAsync();
        return View(lists);
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> ListMovies(int id)
    {
        var userName = User.Identity?.IsAuthenticated == true ? User.Identity.Name : null;
        var list = await dbContext.Lists.AsNoTracking()
            .Include(l => l.MoviesLists)
            .FirstOrDefaultAsync(l => l.ListId == id &&
                (l.IsPublic || (userName != null && l.UserName == userName)));
        if (list == null)
        {
            return NotFound();
        }

        ViewData["CanManage"] = !string.IsNullOrEmpty(userName) && list.UserName == userName;
        var ids = list.MoviesLists.Where(m => m.TmdbMovieId.HasValue)
            .Select(m => m.TmdbMovieId!.Value).Distinct().ToList();
        ViewData["Movies"] = await tmdb.GetMoviesByIdsAsync(ids);
        return View("List", list);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveMovie(int id, int movieListId)
    {
        var list = await FindOwnedList(id);
        if (list == null)
        {
            return NotFound();
        }

        var movie = await dbContext.MoviesLists.FirstOrDefaultAsync(m =>
            m.MovieListId == movieListId && m.ListIdFk == id);
        if (movie == null)
        {
            return NotFound();
        }

        dbContext.MoviesLists.Remove(movie);
        await dbContext.SaveChangesAsync();
        return RedirectToAction(nameof(ListMovies), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMovie(int tmdbMovieId, int listId)
    {
        if (tmdbMovieId <= 0)
        {
            return BadRequest();
        }

        var list = await FindOwnedList(listId);
        if (list == null)
        {
            return NotFound();
        }

        if (!await dbContext.MoviesLists.AnyAsync(m => m.ListIdFk == listId && m.TmdbMovieId == tmdbMovieId))
        {
            dbContext.MoviesLists.Add(new MoviesList
            {
                ListIdFk = listId,
                TmdbMovieId = tmdbMovieId,
                UserName = list.UserName
            });
            await dbContext.SaveChangesAsync();
        }

        return RedirectToAction("IndexMoviesDetails", "MovieDetails", new { id = tmdbMovieId });
    }

    private Task<MovieList?> FindOwnedList(int id)
    {
        var userName = User.Identity?.Name;
        if (string.IsNullOrWhiteSpace(userName))
        {
            return Task.FromResult<MovieList?>(null);
        }

        return dbContext.Lists.FirstOrDefaultAsync(l => l.ListId == id && l.UserName == userName);
    }
}
