using HCL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCL.Repository
{
    public class Repository : IRepository
    {
        BookDbContext context;
        public Repository()
        {
            context = new BookDbContext();
        }
        public bool AddBook(BookDetail book)
        {
            try
            {
                context.BookDetails.Add(book);
                context.SaveChanges();
                return true;
            }catch(Exception e)
            {
                return false;
            }
        }

        public bool RemoveBook(int BookId)
        {
            try
            {
                var x = context.BookDetails.Find(BookId);
                context.BookDetails.Remove(x);
                context.SaveChanges();
                return true;
            }
            catch (Exception e)
            {
                return false;
            }
        }

        public List<BookDetail> ViewAllBooks()
        {
            var listOfBooks = context.BookDetails.ToList();
            return listOfBooks;
        }
    }
}
