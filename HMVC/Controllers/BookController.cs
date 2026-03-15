using HCL.Models;
using HCL.Repository;
using HMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace HMVC.Controllers
{
    public class BookController : Controller
    {
        IRepository repo;
        public BookController(IRepository rp)
        {
            repo = rp;
        }


        public IActionResult ViewAllBooks()
        {
            var listOfBooks = repo.ViewAllBooks();
            return View(listOfBooks);
        }

        public IActionResult AddBook()
        {
            return View();
        }
        [HttpPost]
        public IActionResult AddBook(Book book)
        {
            BookDetail bookDetail = new BookDetail {BookName = book.BookName, Genre = book.Genre, Availability = book.AvailabilityStatus };
            bool status = repo.AddBook(bookDetail);
            if (status == false)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("ViewAllBooks");
        }

        public IActionResult RemoveBook(int id)
        {
            bool status = repo.RemoveBook(id);
            if (status == false)
            {
                return RedirectToAction("Error");
            }
            return RedirectToAction("ViewAllBooks");
        }
        public IActionResult Error()
        {
            return View();
        }
    }
}
