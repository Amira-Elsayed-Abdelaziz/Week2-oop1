using System;
using System.Collections.Generic;
using System.Text;

namespace Week2_oop1
{
    public class Book
    {
        public long BookId { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public decimal Price { get; set; }
        public int CopiesInStock { get; set; }
        public override string ToString()
        {
            return $"Id:{BookId}, Title:{Title}, Genre:{Genre}, Price:{Price}, CopiesInStock:{CopiesInStock}";

        }
    }
}
