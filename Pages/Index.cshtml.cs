using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using PyxisByte.Web.Models;

namespace PyxisByte.Web.Pages;

public class IndexModel : PageModel
{
    public SiteSettings Site { get; }

    public IndexModel(IOptions<SiteSettings> siteOptions)
    {
        Site = siteOptions.Value;
    }
}
