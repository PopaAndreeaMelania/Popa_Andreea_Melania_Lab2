namespace Popa_Andreea_Melania_Lab2.Models
{
    public class Author
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Navigation property
        public ICollection<Book>? Books { get; set; }
    }
}
