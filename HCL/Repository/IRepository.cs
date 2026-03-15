using HCL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HCL.Repository
{
    public interface IRepository
    {
        public bool AddBook(BookDetail book);
        public List<BookDetail> ViewAllBooks();
        public bool RemoveBook(int BookId);
    }
}
