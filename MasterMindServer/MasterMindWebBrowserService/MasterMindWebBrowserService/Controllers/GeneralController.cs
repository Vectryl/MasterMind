using Microsoft.AspNetCore.Mvc;

namespace MasterMindWebBrowserService
{
    public class GeneralController : Controller
    {
        [HttpPost]
        public IActionResult Logout()
        {
            string sessionToken;
            Request.Cookies.TryGetValue("SessionToken", out sessionToken);

            AccountServiceClient.Instance.LogoutAsync(sessionToken).Wait();

            Response.Cookies.Delete("SessionToken");

            return Redirect("/");
        }
    }
}
