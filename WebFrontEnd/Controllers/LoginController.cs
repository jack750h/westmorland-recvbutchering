using Model;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace WebFrontEnd.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService service = new LoginService();

        public ActionResult NoPermission()
        {
            return View();
        }

        public ActionResult Index()
        {
            try
            {
                Session["Username"] = null;
                Session["Access"] = null;
                Session["LastLoggedIn"] = null;

                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a server error, please try again or contact your system administrator.";
                return View();
            }
        }

        [HttpPost]
        public ActionResult Index(string userID, string password)
        {
            try
            {
                if (userID == string.Empty || password == string.Empty)
                {
                    ViewBag.Msg = "Fields cannot be empty.";
                    return View();
                }
                Login log = service.ValidateUser(userID, password);
                if (log == null)
                {
                    ViewBag.Msg = "Account not found or username or password is incorrect, please try again.";
                    return View();
                }
                else
                {
                    service.UpdateLoginTime(log.UserID);

                    Session["Username"] = log.Username;
                    Session["Access"] = log.AccessID;
                    Session["LastLoggedIn"] = log.LastLoggedIn;

                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a server error, please try again or contact your system administrator.";
                return View();
            }
        }

        public ActionResult ManageAccounts()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                return View(service.GetAccounts());
            }
        }

        public ActionResult CreateAccount()
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.AccessLevels = service.GetAccessLevels();

                return View(new Login());
            }
        }

        [HttpPost]
        public ActionResult CreateAccount(Login info)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.AccessLevels = service.GetAccessLevels();
                Regex email = new Regex(@".+\@.+\..+");

                if (string.IsNullOrEmpty(info.Username) || string.IsNullOrWhiteSpace(info.Username) || info.Username.Length > 50)
                {
                    ViewBag.Msg = "Username is required and cannot be more than 50 characters!";
                    return View(info);
                }
                try
                {
                    if (service.DoesUsernameExist(info.Username))
                    {
                        ViewBag.Msg = "Username already exists! Please try another.";
                        return View(info);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a problem creating that account, please contact your system administrators!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.FirstName) || string.IsNullOrWhiteSpace(info.FirstName) || info.FirstName.Length > 100)
                {
                    ViewBag.Msg = "First Name is required and cannot be more than 100 characters!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.LastName) || string.IsNullOrWhiteSpace(info.LastName) || info.LastName.Length > 100)
                {
                    ViewBag.Msg = "Last Name is required and cannot be more than 100 characters!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.EmailAddress) || string.IsNullOrWhiteSpace(info.EmailAddress) || !email.IsMatch(info.EmailAddress))
                {
                    ViewBag.Msg = "Email Address is required and must be in a valid format!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.Password) || string.IsNullOrWhiteSpace(info.Password))
                {
                    ViewBag.Msg = "Password is required!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.ConfirmPassword) || string.IsNullOrWhiteSpace(info.ConfirmPassword))
                {
                    ViewBag.Msg = "Confirm Password is required!";
                    return View(info);
                }
                if (info.Password != info.ConfirmPassword)
                {
                    ViewBag.Msg = "Passwords do not match!";
                    return View(info);
                }
                try
                {
                    if (!service.CreateAccount(info))
                    {
                        ViewBag.Msg = "There was a problem creating that account, please contact your system administrators!";
                        return View(info);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a problem creating that account, please contact your system administrators!";
                    return View(info);
                }

                return RedirectToAction("ManageAccounts");
            }
        }

        public ActionResult EditAccount(int userID)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.AccessLevels = service.GetAccessLevels();

                return View(service.GetAccount(userID));
            }
        }

        [HttpPost]
        public ActionResult EditAccount(Login info)
        {
            if (Session["Username"] == null || (int)Session["Access"] > 1)
            {
                return RedirectToAction("NoPermission", "Login");
            }
            else
            {
                ViewBag.AccessLevels = service.GetAccessLevels();
                Regex email = new Regex(@".+\@.+\..+");

                if (string.IsNullOrEmpty(info.FirstName) || string.IsNullOrWhiteSpace(info.FirstName) || info.FirstName.Length > 100)
                {
                    ViewBag.Msg = "First Name is required and cannot be more than 100 characters!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.LastName) || string.IsNullOrWhiteSpace(info.LastName) || info.LastName.Length > 100)
                {
                    ViewBag.Msg = "Last Name is required and cannot be more than 100 characters!";
                    return View(info);
                }
                if (string.IsNullOrEmpty(info.EmailAddress) || string.IsNullOrWhiteSpace(info.EmailAddress) || !email.IsMatch(info.EmailAddress))
                {
                    ViewBag.Msg = "Email Address is required and must be in a valid format!";
                    return View(info);
                }
                if (!string.IsNullOrEmpty(info.Password) || !string.IsNullOrWhiteSpace(info.Password))
                {
                    if (string.IsNullOrEmpty(info.ConfirmPassword) || string.IsNullOrWhiteSpace(info.ConfirmPassword))
                    {
                        ViewBag.Msg = "Confirm Password is required!";
                        return View(info);
                    }
                    if (info.Password != info.ConfirmPassword)
                    {
                        ViewBag.Msg = "Passwords do not match!";
                        return View(info);
                    }
                }
                try
                {
                    if (!service.EditAccount(info))
                    {
                        ViewBag.Msg = "There was a problem saving that account, please contact your system administrators!";
                        return View(info);
                    }
                }
                catch (Exception ex)
                {
                    ViewBag.Msg = $"{ex.Message}{Environment.NewLine}There was a problem saving that account, please contact your system administrators!";
                    return View(info);
                }

                return RedirectToAction("ManageAccounts");
            }
        }
    }
}