using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookstore.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int ISBN { get; set; }
        public int price { get; set; }
        public int numberOfPages { get; set; }
        public int Year { get; set; }

        public Categorie categorie { get; set; }
    }
}
