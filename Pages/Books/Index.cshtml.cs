using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sebastian_Ioana_Lab2.Pages.Books
{
    public class IndexModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2Context _context;
        public IndexModel(Sebastian_Ioana_Lab2Context context) => _context = context;

        public IList<Book> Book { get; set; } = new List<Book>();
        public SelectList Authors { get; set; } = default!;

        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        public async Task OnGetAsync()
        {
            var authors = await _context.Author
                .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
                .ToListAsync();

            // dacă n-ai FullName în Author, folosește "LastName"
            Authors = new SelectList(authors, "ID", "FullName");

            var query = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .AsQueryable();

            if (AuthorID.HasValue)
                query = query.Where(b => b.AuthorID == AuthorID);

            Book = await query.ToListAsync();
        }
    }
}
