using Goia_Alexandru_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Goia_Alexandru_Lab2.Pages.Borrowings
{
    public class DetailsModel : PageModel
    {
        private readonly Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context _context;

        public DetailsModel(Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context context)
        {
            _context = context;
        }

        public Borrowing Borrowing { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var borrowing = await _context.Borrowing
                            .Include(b => b.Member)
                            .Include(b => b.Book)
                            .FirstOrDefaultAsync(m => m.ID == id);

            if (borrowing is not null)
            {
                Borrowing = borrowing;

                return Page();
            }

            return NotFound();
        }
    }
}
