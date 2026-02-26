using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace MasterMindWebBrowserService.Pages
{
    public class SignUpModel : PageModel
    {
        [BindProperty]
        public string UserName { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string Email { get; set; }


        public SignUpModel()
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
            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Password) || string.IsNullOrWhiteSpace(Email))
                return Page();  // Return the page with validation errors

            try
            {
                Password = Hash.HashPassword(Password);

                object sessionTokenObj = await AccountApiClient.Instance.SignUp(UserName.Trim(), Email.Trim(), Password.Trim());
                if (sessionTokenObj == null)
                    throw new Exception();

                string sessionToken = sessionTokenObj.ToString();

                SetCookie("SessionToken", sessionToken); // unsuccessful signup throws an error in .ToString()

                // Redirect to index on successful signup
                return RedirectToPage("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Invalid signup attempt. Please try again.";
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
