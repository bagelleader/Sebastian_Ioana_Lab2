using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using Microsoft.AspNetCore.Authorization;


namespace Sebastian_Ioana_Lab2.Pages.Books
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2Context _context;

        public DetailsModel(Sebastian_Ioana_Lab2Context context)
        {
            _context = context;
        }

        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Book = await _context.Book
                   .Include(b => b.Publisher)
                   .Include(b => b.Author)
                   .Include(b => b.BookCategories)
                       .ThenInclude(bc => bc.Category)
                   .AsNoTracking()
                   .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null)
            {
                return NotFound();
            }

            return Page();
        }
    }
}
