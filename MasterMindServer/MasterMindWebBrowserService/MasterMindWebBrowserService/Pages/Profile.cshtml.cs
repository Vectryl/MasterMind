using MasterMindWebBrowserService;
using MasterMindWebBrowserService.ApiClients;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;
using System.ComponentModel.DataAnnotations;

namespace MasterMindWebBrowserService.Pages
{
    public class ProfileModel : PageModel
    {
        public bool IsOwnPage { get; set; }
        public User Profile { get; private set; }
        public GameLogList RecentGames { get; private set; }

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string CurrentPassword { get; set; }

        [BindProperty]
        public string NewPassword { get; set; }

        [BindProperty]
        public string NewPasswordConfirmation { get; set; }

        [BindProperty]
        public string IsPassword { get; set; }

        public ProfileModel()
        {
        }

        public async Task<IActionResult> OnGet(string username = null)
        {
            User thisUser = await GetPlayerData();

            if (thisUser == null)
                return RedirectToPage("Index");

            int id;

            if (!string.IsNullOrEmpty(username))
                id = await GetUserID(username);

            else
                id = await GetUserID();


            if (id == -1)
                return RedirectToPage("Index");

            Profile = await GetUserByID(id);
            if (Profile == null)
                return RedirectToPage("Index");

            ViewData["UserName"] = thisUser.Name;

            RecentGames = await ViewModelApiClient.Instance.GetPreviousGamesAsync(id);

            string theme = HttpContext.Items["theme"] as string ?? "dark";
            ViewData["Theme"] = theme;

            IsOwnPage = thisUser.ID == Profile.ID;

            return Page();
        }

        string errorMessage = string.Empty;
        public async Task<IActionResult> OnPost()
        {
            try
            {
                Profile = await GetPlayerData();
                bool isPasswordUpdate = IsPassword == "True";

                ModelState.Clear();

                if (!isPasswordUpdate)
                {
                    if (string.IsNullOrWhiteSpace(Name))
                        ModelState.AddModelError(nameof(Name), "Name is required");

                    if (string.IsNullOrWhiteSpace(Email))
                        ModelState.AddModelError(nameof(Email), "Email is required");
                    else if (!new EmailAddressAttribute().IsValid(Email))
                        ModelState.AddModelError(nameof(Email), "Invalid email format");
                }

                if (string.IsNullOrWhiteSpace(CurrentPassword))
                    ModelState.AddModelError(nameof(CurrentPassword), "Current password is required");
                else if (!Hash.VerifyPassword(CurrentPassword, Profile.Password))
                    ModelState.AddModelError(nameof(CurrentPassword), "Incorrect current password");

                if (!string.IsNullOrWhiteSpace(NewPassword))
                {
                    if (NewPassword.Length < 8)
                        ModelState.AddModelError(nameof(NewPassword), "Password must be at least 8 characters");

                    if (NewPassword != NewPasswordConfirmation)
                        ModelState.AddModelError(nameof(NewPasswordConfirmation), "Passwords do not match");
                }
                else if (isPasswordUpdate)
                {
                    ModelState.AddModelError(nameof(NewPassword), "New password is required");
                }

                if (!ModelState.IsValid)
                {
                    var errorMessages = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage);

                    if (isPasswordUpdate) TempData["PasswordErrorMessage"] = string.Join("<br>", errorMessages);
                    else TempData["ErrorMessage"] = string.Join("<br>", errorMessages);
                    return await OnGet();
                }

                if (!isPasswordUpdate)
                {
                    Profile.Name = Name;
                    Profile.Email = Email;
                }

                if (!string.IsNullOrWhiteSpace(NewPassword))
                    Profile.Password = Hash.HashPassword(NewPassword);

                var success = isPasswordUpdate
                    ? await AccountApiClient.Instance.UpdatePassword(Profile)
                    : await AccountApiClient.Instance.UpdateInformation(Profile);

                if (!success)
                    throw new Exception("API update failed");

                if (isPasswordUpdate)
                    TempData["PasswordSuccessMessage"] = "Password updated successfully!";
                else TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "An error occurred while updating. Please try again.");

                if (IsPassword == "True") TempData["PasswordErrorMessage"] = "An error occurred while updating. Please try again.";
                else TempData["ErrorMessage"] = "An error occurred while updating. Please try again.";
            }

            return await OnGet();
        }

        private async Task<User> GetUserByID(int id)
        {
            return await ViewModelApiClient.Instance.GetUserAsync(id);
        }

        private async Task<int> GetUserID()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);

            User p = await AccountServiceClient.Instance.GetUserAsync(sessionToken);

            if (p == null)
                return -1;
            return p.ID;
        }
        private async Task<int> GetUserID(string username)
        {
            Player player = await ViewModelApiClient.Instance.GetUserByNameAsync(username);
            return player?.ID ?? -1;
        }

        public async Task<User> GetPlayerData()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);

            return await AccountServiceClient.Instance.GetUserAsync(sessionToken);
        }
    }
}
