using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using E_commercewebsiteproject.Models;
using MySql.Data.MySqlClient;

namespace E_commercewebsiteproject.Controllers
{
    public class ProductController : Controller
    {
        static List<Product> products = new List<Product>()
        {
            new Product()
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price=50000,
                ImageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853"

            },
            new Product()
            {
                ProductId = 2,
                ProductName="Mobile",
                Price=20000,
                ImageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9"

            },
            new Product()
            {
                ProductId = 3,
                ProductName="Headphones",
                Price=10000,
                ImageUrl = "https://images.unsplash.com/photo-1505740420928-5e560c06d30e"
            },
            new Product()
            {
                ProductId=4,
                ProductName="Saree",
                Price=5000,
                ImageUrl = "https://images.unsplash.com/photo-1610030469983-98e550d6193c"
            }
        };

        // CART LIST

        static List<Product> cart = new List<Product>();

        // SEARCH PRODUCTS


        public ActionResult Index(string search)
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            var result = products;

            if (!string.IsNullOrEmpty(search))
            {
                result = products
                    .Where(x => x.ProductName
                    .ToLower()
                    .Contains(search.ToLower()))
                    .ToList();
            }

            return View(result);
        }
        // ADD TO CART

        public ActionResult AddToCart(int id)
        {
            var product = products
                .FirstOrDefault(x => x.ProductId == id);

            cart.Add(product);

            return RedirectToAction("Cart");
        }

        // VIEW CART

        public ActionResult Cart()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            return View(cart);
        }

        // PAYMENT PAGE

        public ActionResult Payment()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }


            return View();
        }

        public ActionResult OrderSuccess()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public ActionResult OrderSuccess(string payment)
        {
            ViewBag.PaymentMethod = payment;

            // Clear cart after successful order
            cart.Clear();

            return View();
        }






















    }
}