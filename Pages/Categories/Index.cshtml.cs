using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Popa_Andreea_Melania_Lab2.Data;
using Popa_Andreea_Melania_Lab2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Popa_Andreea_Melania_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Popa_Andreea_Melania_Lab2.Data.Popa_Andreea_Melania_Lab2Context _context;

        public IndexModel(Popa_Andreea_Melania_Lab2.Data.Popa_Andreea_Melania_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
        public int CategoryID { get; set; }
        public IEnumerable<Book> Books { get; set; }

        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            if (id != null)
            {
                CategoryID = id.Value;
                var category = Category.Single(c => c.ID == id.Value);
                Books = category.BookCategories.Select(bc => bc.Book);
            }
        }
    }
}
