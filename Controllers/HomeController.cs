using Microsoft.AspNetCore.Mvc;
using BookStoreApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookStoreApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index(string search)
        {
            // 10 fully initialized books
            var books = new List<Book>
            {
                new Book{ Id=1, Title="The God of Small Things", Author=new Author{ Name="Arundhati Roy" }, Publisher=new Publisher{ Name="IndiaInk" } },
                new Book{ Id=2, Title="Midnight's Children", Author=new Author{ Name="Salman Rushdie" }, Publisher=new Publisher{ Name="Jonathan Cape" } },
                new Book{ Id=3, Title="The White Tiger", Author=new Author{ Name="Aravind Adiga" }, Publisher=new Publisher{ Name="Harper Collins" } },
                new Book{ Id=4, Title="Train to Pakistan", Author=new Author{ Name="Khushwant Singh" }, Publisher=new Publisher{ Name="Grove Press" } },
                new Book{ Id=5, Title="A Suitable Boy", Author=new Author{ Name="Vikram Seth" }, Publisher=new Publisher{ Name="Viking Press" } },
                new Book{ Id=6, Title="The Palace of Illusions", Author=new Author{ Name="Chitra Banerjee Divakaruni" }, Publisher=new Publisher{ Name="Doubleday" } },
                new Book{ Id=7, Title="Malgudi Days", Author=new Author{ Name="R.K. Narayan" }, Publisher=new Publisher{ Name="Indian Thought Publications" } },
                new Book{ Id=8, Title="The Immortals of Meluha", Author=new Author{ Name="Amish Tripathi" }, Publisher=new Publisher{ Name="Westland Press" } },
                new Book{ Id=9, Title="Five Point Someone", Author=new Author{ Name="Chetan Bhagat" }, Publisher=new Publisher{ Name="Rupa & Co." } },
                new Book{ Id=10, Title="Gitanjali", Author=new Author{ Name="Rabindranath Tagore" }, Publisher=new Publisher{ Name="India Society" } }
            };

            // Filter books using Query String
            var filtered = string.IsNullOrEmpty(search) ? books : books
                .Where(b => b.Title.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Session for cart ID
            HttpContext.Session.SetString("CartID", "98765");

            // Cookie for preferred genre
            if (!Request.Cookies.ContainsKey("PreferredGenre"))
                Response.Cookies.Append("PreferredGenre", "Fantasy");

            var hour = DateTime.Now.Hour;
            string img = "";
            string greeting = "";

            if (hour >= 5 && hour < 12)
            {
                greeting = "Good Morning! Time for a new story.";
                img = "/images/morning_bookstore.jpg";
            }
            else if (hour >= 12 && hour < 18)
            {
                greeting = "Good Afternoon! Take a break and read a book.";
                img = "/images/afternoon_bookstore.jpg";
            }
            else
            {
                greeting = "Good Evening! A perfect time to get lost in a book.";
                img = "/images/evening_bookstore.jpg";
            }

            ViewBag.GreetingText = greeting;
            ViewBag.GreetingImage = img;
            ViewBag.BookstoreImageUrl = "http://googleusercontent.com/image_generation_content/0";


            return View(filtered);
        }
    }
}