using ESTG_Movies_Social_Network.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ESTG_Movies_Social_Network.Controllers;

public class FeedController : Controller
{
    private readonly MoviesSocialNetworkDbContext dbContext;
    private const int PageSize = 20;

    public FeedController(MoviesSocialNetworkDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    [HttpGet]
    public async Task<IActionResult> IndexFeed(int reviewPage = 1, int discussionPage = 1)
    {
        reviewPage = Math.Clamp(reviewPage, 1, 1000000);
        discussionPage = Math.Clamp(discussionPage, 1, 1000000);

        var reviews = dbContext.Comments.AsNoTracking().Where(c => c.Rating.HasValue);
        var discussions = dbContext.Discussions.AsNoTracking();
        var reviewCount = await reviews.CountAsync();
        var discussionCount = await discussions.CountAsync();
        var reviewPages = Math.Max(1, (int)Math.Ceiling(reviewCount / (double)PageSize));
        var discussionPages = Math.Max(1, (int)Math.Ceiling(discussionCount / (double)PageSize));
        reviewPage = Math.Min(reviewPage, reviewPages);
        discussionPage = Math.Min(discussionPage, discussionPages);

        ViewData["AllReviews"] = await reviews.OrderByDescending(c => c.CreatedDate)
            .ThenByDescending(c => c.CommentId)
            .Skip((reviewPage - 1) * PageSize).Take(PageSize).ToListAsync();
        ViewData["AllDiscusion"] = await discussions.OrderByDescending(d => d.CreatedDate)
            .ThenByDescending(d => d.DiscussionId)
            .Skip((discussionPage - 1) * PageSize).Take(PageSize).ToListAsync();
        ViewData["ReviewPage"] = reviewPage;
        ViewData["DiscussionPage"] = discussionPage;
        ViewData["ReviewPages"] = reviewPages;
        ViewData["DiscussionPages"] = discussionPages;
        return View("IndexFeed");
    }
}
