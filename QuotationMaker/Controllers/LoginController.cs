using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using QuotationMaker.DAL;
using QuotationMaker.Models;

namespace QuotationMaker.Controllers
{
    public class LoginController : Controller
    {
        private readonly Login_DAL _dal;

        public LoginController(Login_DAL dal)
        {
            _dal = dal;
        }

        [HttpPost]
        public IActionResult UserLogin([FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return Json(new { success = false, error = "Invalid request data" });
            }

            bool isValid = _dal.ValidateUser(request.username, request.password);

            if (!isValid)
                return Json(new { success = false });

            bool isAdmin = _dal.GetUserName(request.username, out string fullName);

            // Server-side protection
            HttpContext.Session.SetString("IsAdmin", isAdmin.ToString());
            HttpContext.Session.SetString("Name", fullName);

            return Json(new
            {
                success = true,
                fullName = fullName,
                isAdmin = isAdmin
            });
        }

    }
}
