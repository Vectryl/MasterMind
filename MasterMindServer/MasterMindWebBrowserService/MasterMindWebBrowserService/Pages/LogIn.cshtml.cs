using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
using Model;

namespace MasterMindWebBrowserService.Pages
{
    public class LogInModel : PageModel
    {
        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string Email { get; set; }

        public LogInModel()
        {
        }

        public async Task<IActionResult> OnGet()
        {
            Request.Cookies.TryGetValue("SessionToken", out string token);
            if ((await AccountServiceClient.Instance.GetUserAsync(token)) != null)
                return RedirectToPage("Index");

            string theme = HttpContext.Items["theme"] as string ?? "light";
            ViewData["Theme"] = theme;
            return Page();
        }
        public async Task<IActionResult> OnPost()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                return Page();  // Return the page with validation errors

            try
            {
                string sessionToken = await AccountApiClient.Instance.Login(Email, Password);

                if (sessionToken == string.Empty)
                    throw new Exception("invalid login");

                // Set cookies after successful login.
                SetCookie("SessionToken", sessionToken);

                // Redirect to index on successful login
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                if (ex.Message != "invalid login")
                    Console.WriteLine(ex.Message);
                TempData["ErrorMessage"] = "Invalid login attempt. Please try again.";
                return await OnGet();
            }
        }
        private void SetCookie(string key, string value, bool httpOnly = true, bool secure = true, int hoursToExpire = 1, SameSiteMode? sameSite = null)
        {
            var options = new CookieOptions
            {
                HttpOnly = httpOnly,
                Secure = secure
            };
            if (sameSite.HasValue)
            {
                options.SameSite = sameSite.Value;
            }
            Response.Cookies.Append(key, value, options);
        }
    }
}
