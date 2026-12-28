using System;
using System.Diagnostics;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using ContactManagementSystem.Models;
using ContactManagementSystem.Services;

namespace ContactManagementSystem.Controllers
{
    public class UserController : Controller
    {
        private const int SessionMinutes = 20;
        private const int RememberMeMinutes = 525600; // one year

        private readonly CMSEntities _db = new CMSEntities();
        private readonly AccountMailer _mailer = new AccountMailer();

        [HttpGet]
        public ActionResult Registration()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Registration([Bind(Include = "FirstName,LastName,EmailID,Password,ConfirmPassword")] User user)
        {
            if (!ModelState.IsValid)
            {
                return View(user);
            }

            if (_db.Users.Any(u => u.EmailID == user.EmailID))
            {
                ModelState.AddModelError("EmailID", "This email address already has an account.");
                return View(user);
            }

            user.Password = Crypto.HashPassword(user.Password);
            user.ConfirmPassword = user.Password; // the model compares the two again when it is saved
            user.ActivationCode = Guid.NewGuid();
            user.IsEmailVerified = false;
            _db.Users.Add(user);
            _db.SaveChanges();

            try
            {
                var link = Url.Action("VerifyAccount", "User", new { id = user.ActivationCode }, Request.Url.Scheme);
                _mailer.SendVerificationLink(user.EmailID, link);
            }
            catch (SmtpException exception)
            {
                Trace.TraceError("The verification email could not be sent: {0}", exception);

                // Without the email the account can never be used, and the address would stay taken.
                _db.Users.Remove(user);
                _db.SaveChanges();

                ModelState.AddModelError("", "The verification email could not be sent. Please try again later.");
                return View(user);
            }

            ViewBag.RegisteredEmail = user.EmailID;
            return View();
        }

        // Opening the link only shows a button. Mail scanners open links too, and they must not activate an account.
        [HttpGet]
        public ActionResult VerifyAccount(string id)
        {
            var user = FindByActivationCode(id);
            ViewBag.LinkIsValid = user != null;
            ViewBag.Activated = user != null && user.IsEmailVerified;
            return View();
        }

        [HttpPost, ActionName("VerifyAccount")]
        [ValidateAntiForgeryToken]
        public ActionResult ActivateAccount(string id)
        {
            var user = FindByActivationCode(id);
            if (user != null && !user.IsEmailVerified)
            {
                user.IsEmailVerified = true;
                SaveWithoutPasswordCheck();
            }
            return RedirectToAction("VerifyAccount", new { id });
        }

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(UserLogin login, string returnUrl = "")
        {
            if (!ModelState.IsValid)
            {
                return View(login);
            }

            var user = _db.Users.FirstOrDefault(u => u.EmailID == login.EmailID);
            if (user == null || !Crypto.VerifyPassword(login.Password, user.Password))
            {
                ModelState.AddModelError("", "The email address or password is not correct.");
                return View(login);
            }

            // Checked after the password, so a stranger cannot find out which addresses have an account.
            if (!user.IsEmailVerified)
            {
                ModelState.AddModelError("", "Please verify your email address first.");
                return View(login);
            }

            if (Crypto.NeedsUpgrade(user.Password))
            {
                user.Password = Crypto.HashPassword(login.Password);
                SaveWithoutPasswordCheck();
            }

            SignIn(user.EmailID, login.RememberMe);

            return Url.IsLocalUrl(returnUrl) ? (ActionResult)Redirect(returnUrl) : RedirectToAction("Index", "Home");
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            return RedirectToAction("Login");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }

            base.Dispose(disposing);
        }

        private User FindByActivationCode(string id)
        {
            Guid activationCode;
            return Guid.TryParse(id, out activationCode)
                ? _db.Users.FirstOrDefault(u => u.ActivationCode == activationCode)
                : null;
        }

        private void SignIn(string email, bool rememberMe)
        {
            var ticket = new FormsAuthenticationTicket(email, rememberMe, rememberMe ? RememberMeMinutes : SessionMinutes);
            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Secure = Request.IsSecureConnection,
                SameSite = SameSiteMode.Lax
            };

            // Without an expiry date the browser forgets the login when it closes.
            if (rememberMe)
            {
                cookie.Expires = ticket.Expiration;
            }

            Response.Cookies.Add(cookie);
        }

        // A user read from the database has no ConfirmPassword, so the "passwords match" rule would always fail.
        private void SaveWithoutPasswordCheck()
        {
            _db.Configuration.ValidateOnSaveEnabled = false;
            _db.SaveChanges();
        }
    }
}
