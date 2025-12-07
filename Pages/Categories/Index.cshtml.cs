using Goia_Alexandru_Lab2.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Goia_Alexandru_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context _context;

        public IndexModel(Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context context)
        {
            _context = context;
        }

        public IList<Category> Category { get; set; } = default!;
        public int CategoryID { get; set; }
        public IList<Book> Books { get; set; } = default!;

        public Book Book;


        public async Task OnGetAsync(int? id)
        {
            Category = await _context.Category.ToListAsync();
            if (id != null)
            {
                this.CategoryID = id.Value;
                Books = _context.BookCategory.Where(bc => bc.CategoryID == id).Select(bc => bc.Book).ToList();
            }
        }
    }
}
