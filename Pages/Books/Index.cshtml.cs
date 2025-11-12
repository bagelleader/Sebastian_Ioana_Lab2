using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace Sebastian_Ioana_Lab2.Pages.Books
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2Context _context;
        public IndexModel(Sebastian_Ioana_Lab2Context context) => _context = context;

        // view-model (cărți + categoriile cărții selectate)
        public BookData BookData { get; set; } = new BookData();

        // dropdown autori
        public SelectList Authors { get; set; } = default!;

        // pentru a reafișa în UI ce a ales userul
        public string? CurrentFilter { get; set; }
        public int? CurrentAuthor { get; set; }

        // pentru sortare (ce îi dăm în view)
        public string TitleSort { get; set; } = string.Empty;
        public string DateSort { get; set; } = string.Empty;
        public string PriceSort { get; set; } = string.Empty;
        public string CurrentSort { get; set; } = string.Empty;

        // parametrii din query
        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? id { get; set; }          // carte selectată

        [BindProperty(SupportsGet = true)]
        public int? categoryID { get; set; }  // filtrare după categorie (opțional)

        [BindProperty(SupportsGet = true)]
        public string? sortOrder { get; set; }  // ← pas 10-11

        public int? BookID { get; set; }

        public async Task OnGetAsync()
        {
            // pentru butoanele de sortare din view
            CurrentSort = sortOrder;
            TitleSort = string.IsNullOrEmpty(sortOrder) ? "title_desc" : "";
            DateSort = sortOrder == "date" ? "date_desc" : "date";
            PriceSort = sortOrder == "price" ? "price_desc" : "price";

            // ca să reafișăm în input
            CurrentFilter = SearchString;
            CurrentAuthor = AuthorID;

            // 1. dropdown autori
            var authors = await _context.Author
                .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
                .ToListAsync();
            Authors = new SelectList(authors, "ID", "FullName");

            // 2. query de bază
            var booksIQ = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .AsQueryable();

            // 3. filtrare după autor
            if (AuthorID.HasValue)
            {
                booksIQ = booksIQ.Where(b => b.AuthorID == AuthorID.Value);
            }

            // 4. filtrare după titlu
            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var search = SearchString.Trim();
                booksIQ = booksIQ.Where(b => b.Title.Contains(search));
            }

            // 5. sortare (pas 10-11)
            booksIQ = sortOrder switch
            {
                "title_desc" => booksIQ.OrderByDescending(b => b.Title),
                "date" => booksIQ.OrderBy(b => b.PublishingDate),
                "date_desc" => booksIQ.OrderByDescending(b => b.PublishingDate),
                "price" => booksIQ.OrderBy(b => b.Price),
                "price_desc" => booksIQ.OrderByDescending(b => b.Price),
                _ => booksIQ.OrderBy(b => b.Title)
            };

            // 6. ia lista finală
            BookData.Books = await booksIQ.ToListAsync();

            // 7. dacă s-a selectat o carte, pregătește categoriile pt afișare
            if (id.HasValue)
            {
                BookID = id.Value;
                var selectedBook = BookData.Books.FirstOrDefault(b => b.ID == id.Value);
                if (selectedBook != null)
                {
                    BookData.Categories = selectedBook.BookCategories
                        .Select(bc => bc.Category!)
                        .OrderBy(c => c.CategoryName)
                        .ToList();
                }
            }

            // 8. filtrare după categorie (opțional, dacă pdf-ul zice)
            if (categoryID.HasValue)
            {
                BookData.Books = BookData.Books
                    .Where(b => b.BookCategories.Any(bc => bc.CategoryID == categoryID.Value))
                    .ToList();
            }
        }
    }
}
