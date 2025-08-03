using System.Collections.Generic;

namespace PRELIM_LIBRARY_BSIT_31Section_Lorenzo_Raquem.Models
{
    public class Library
    {
        public int Id { get; set; }
        public string Location { get; set; }

        public List<Book> ListOfBooks { get; set; } = new();
    }
}
