using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using E_commercewebsiteproject.Models;
using Microsoft.Ajax.Utilities;
using MySql.Data.MySqlClient;

namespace E_commercewebsiteproject.Controllers
{
    public class AccountController : Controller
    {
        public ActionResult Register()
        {
            return View();
        }

        // REGISTER POST

        [HttpPost]
        public ActionResult Register(User user)
        {
            string cs =
                ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            MySqlConnection con = new MySqlConnection(cs);

            string query =
                "INSERT INTO Users(Name,Email,Password) VALUES(@Name,@Email,@Password)";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", user.Name);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            con.Open();

            cmd.ExecuteNonQuery();

            con.Close();

            return RedirectToAction("Login");
        }

        // LOGIN GET

        public ActionResult Login()
        {

            return View();
        }



        // LOGIN POST

        [HttpPost]
        public ActionResult Login(User user)
        {
            string cs =
                ConfigurationManager.ConnectionStrings["DbConnection"].ConnectionString;

            MySqlConnection con = new MySqlConnection(cs);

            string query =
                "SELECT * FROM Users WHERE Email=@Email AND Password=@Password";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);

            con.Open();

            MySqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Session["User"] = user.Email;

                return RedirectToAction("Index", "Product");
            }

            ViewBag.Message = "Invalid Email or Password";

            return View();
        }

        // LOGOUT

        public ActionResult Logout()
        {
            Session.Clear();

            // Clear and destroy session

            Session.Abandon();

            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));

            return RedirectToAction("Login");
        }


    }
}