using ESTG_Movies_Social_Network.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ESTG_Movies_Social_Network.Data;

public class ESTG_Movies_Social_NetworkContext : IdentityDbContext<ESTG_Movies_Social_NetworkUser>
{
    public ESTG_Movies_Social_NetworkContext()
    {

    }
    public ESTG_Movies_Social_NetworkContext(DbContextOptions<ESTG_Movies_Social_NetworkContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
}
