# PyxisByte.Web

ASP.NET Core 8 MVC corporate website.

## Run
    dotnet run

Then open https://localhost:7100.

## Customise
- Company name, tagline and contact email: `appsettings.json` -> `Site`
- Page content: `Views/Home/Index.cshtml`
- Header and footer: `Views/Shared/_Layout.cshtml`
- Styles and colour tokens: `wwwroot/css/site.css` (`:root` variables)

## Publish
    dotnet publish -c Release -o ./publish
