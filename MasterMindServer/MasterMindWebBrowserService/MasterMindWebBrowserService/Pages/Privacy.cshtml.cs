using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace MasterMindWebBrowserService.Pages
{
    public class PrivacyModel : PageModel
    {
        public async void OnGet()
        {
            string theme = HttpContext.Items["theme"] as string ?? "dark";
            ViewData["Theme"] = theme;

            string sessionToken = HttpContext.Request.Cookies["SessionToken"];
            User user = await AccountServiceClient.Instance.GetUserAsync(sessionToken);
            ViewData["UserName"] = user == null ? "Guest" : user.Name;
        }

        public async Task<User> GetPlayerData()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);

            return await AccountServiceClient.Instance.GetUserAsync(sessionToken);
        }
    }
}