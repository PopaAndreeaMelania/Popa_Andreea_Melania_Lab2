using System.Collections.Generic;

namespace Popa_Andreea_Melania_Lab2.Models.ViewModels
{
    public class BookData
    {
        public IEnumerable<Book> Books { get; set; }
        public IEnumerable<Category> Categories { get; set; }
    }
}
