using MasterMindWebBrowserService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace MasterMindWebBrowserService.Pages
{
    public class IndexModel : PageModel
    {
        public string UserName { get; private set; }
        public bool IsLoggedIn { get; private set; }
        public User user { get; private set; }

        public async Task<IActionResult> OnGet()
        {
            string theme = HttpContext.Items["theme"] as string ?? "dark";
            ViewData["Theme"] = theme;

            string sessionToken = HttpContext.Request.Cookies["SessionToken"];
            user = await AccountServiceClient.Instance.GetUserAsync(sessionToken);
            IsLoggedIn = user != null;
            UserName = user == null ? "Guest" : user.Name;
            ViewData["UserName"] = UserName;
            return Page();
        }
    }
}