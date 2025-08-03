using System.Collections.Generic;

namespace PRELIM_LIBRARY_BSIT_31Section_Lorenzo_Raquem.Models
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }

        public List<Book> Books { get; set; } = new();
    }
}
