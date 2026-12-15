using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;
using PyxisByte.Web.Models;

namespace PyxisByte.Web.Pages;

public class ErrorModel : PageModel
{
    public SiteSettings Site { get; }

    public ErrorModel(IOptions<SiteSettings> siteOptions)
    {
        Site = siteOptions.Value;
    }
}
