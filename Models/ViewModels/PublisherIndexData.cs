using Popa_Andreea_Melania_Lab2.Models;

namespace Popa_Andreea_Melania_Lab2.Models.ViewModels
{
    public class PublisherIndexData
    {
        public IEnumerable<Publisher> Publishers { get; set; }
        public IEnumerable<Book> Books { get; set; }
    }
}
