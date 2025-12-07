using Goia_Alexandru_Lab2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Goia_Alexandru_Lab2.Pages.Publishers
{
    public class CreateModel : PageModel
    {
        private readonly Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context _context;

        public CreateModel(Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Publisher Publisher { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            Publisher.Books = new List<Book>();
            _context.Publisher.Add(Publisher);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
