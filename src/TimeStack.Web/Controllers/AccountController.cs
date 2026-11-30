using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace TimeStack.Web.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Initiates an Auth0 authentication challenge and redirects to the root URL after authentication.
        /// </summary>
        /// <returns>An action result that challenges the user to authenticate with Auth0.</returns>
        [AllowAnonymous]
        public IActionResult Login()
        {
            return Challenge
            (
                new Microsoft.AspNetCore.Authentication.AuthenticationProperties
                {
                    RedirectUri = "/"
                },
                "Auth0"
            );
        }

        /// <summary>
        /// Signs out of Auth0 and the local cookie authentication session, then redirects to the site root.
        /// </summary>
        /// <returns>An action result that signs out of the configured authentication schemes.</returns>
        public IActionResult Logout()
        {
            return SignOut
            (
                new Microsoft.AspNetCore.Authentication.AuthenticationProperties
                {
                    RedirectUri = "/"
                },
                "Auth0",
                Microsoft.AspNetCore.Authentication.Cookies.CookieAuthenticationDefaults.AuthenticationScheme
            );
        }

        public IActionResult Profile()
        {
            return View();
        }
    }
}