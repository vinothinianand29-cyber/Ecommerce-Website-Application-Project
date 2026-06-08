using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace E_commercewebsiteproject.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public int Price { get; set; }
        public string ImageUrl { get; set; }

        

    }
}