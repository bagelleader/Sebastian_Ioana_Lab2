using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace Sebastian_Ioana_Lab2.Pages.Books
{
    [Authorize]
    public class EditModel : BookCategoriesPageModel
    {
        private readonly Sebastian_Ioana_Lab2Context _context;
        public EditModel(Sebastian_Ioana_Lab2Context context) => _context = context;

        [BindProperty]
        public Book Book { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Book = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) // ← include Author conform Lab 2
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.ID == id);

            if (Book == null) return NotFound();

            
            PopulateAssignedCategoryData(_context, Book);
          
            var authors = await _context.Author
                .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
                .Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName })
                .ToListAsync();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", Book.AuthorID);
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", Book.PublisherID);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id, string[] selectedCategories)
        {
            if (id == null) return NotFound();

            var bookToUpdate = await _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author) // ← include Author și aici
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.ID == id);

            if (bookToUpdate == null) return NotFound();
            
            if (await TryUpdateModelAsync<Book>(
                    bookToUpdate,
                    "Book",
                    b => b.Title,
                    b => b.AuthorID,        
                    b => b.Price,
                    b => b.PublishingDate,
                    b => b.PublisherID))
            {
                UpdateBookCategories(_context, selectedCategories, bookToUpdate);
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }
           
            UpdateBookCategories(_context, selectedCategories, bookToUpdate);
            PopulateAssignedCategoryData(_context, bookToUpdate);

            var authors = await _context.Author
                .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
                .Select(a => new { a.ID, FullName = a.FirstName + " " + a.LastName })
                .ToListAsync();

            ViewData["AuthorID"] = new SelectList(authors, "ID", "FullName", bookToUpdate.AuthorID);
            ViewData["PublisherID"] = new SelectList(_context.Publisher, "ID", "PublisherName", bookToUpdate.PublisherID);

            return Page();
        }
    }
}
