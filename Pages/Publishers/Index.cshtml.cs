using Goia_Alexandru_Lab2.Models;
using Goia_Alexandru_Lab2.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Goia_Alexandru_Lab2.Pages.Publishers
{
    public class IndexModel : PageModel
    {
        private readonly Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context _context;

        public IndexModel(Goia_Alexandru_Lab2.Data.Goia_Alexandru_Lab2Context context)
        {
            _context = context;
        }

        public IList<Publisher> Publisher { get; set; } = default!;
        public PublisherIndexData PublisherData { get; set; }
        public int PublisherID { get; set; }
        public int BookID { get; set; }

        public async Task OnGetAsync(int? id, int? bookID)
        {
            PublisherData = new PublisherIndexData();
            PublisherData.Publishers = await _context.Publisher
                .Include(i => i.Books!)
                .ThenInclude(c => c.Author)
                .OrderBy(i => i.PublisherName)
                .ToListAsync();

            if (id != null)
            {
                PublisherID = id.Value;
                Publisher publisher = PublisherData.Publishers.Where(i => i.ID == id.Value).Single();
                PublisherData.Books = publisher.Books;
            }
            //Publisher = await _context.Publisher.ToListAsync();
        }
    }
}
