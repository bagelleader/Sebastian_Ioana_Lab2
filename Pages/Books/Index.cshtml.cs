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

        // View-model pentru pagina Index (conține lista de cărți și categoriile aferente)
        public BookData BookData { get; set; } = new BookData();

        // Pentru dropdown-ul de autori (filtrare)
        public SelectList Authors { get; set; } = default!;

        // Parametri din querystring (SupportsGet) pentru filtrări/seleții
        [BindProperty(SupportsGet = true)]
        public int? AuthorID { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? id { get; set; }              // id carte selectată
        [BindProperty(SupportsGet = true)]
        public int? categoryID { get; set; }      // id categorie selectată (opțional)

        // Id-ul cărții selectate (util în view pentru evidențiere)
        public int? BookID { get; set; }

        public async Task OnGetAsync()
        {
            // 1) Populăm dropdown-ul de autori
            var authors = await _context.Author
                .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
                .ToListAsync();

            Authors = new SelectList(authors, "ID", "FullName");

            // 2) Construim interogarea cu toate includerile necesare
            var booksIQ = _context.Book
                .Include(b => b.Publisher)
                .Include(b => b.Author)
                .Include(b => b.BookCategories)
                    .ThenInclude(bc => bc.Category)
                .AsNoTracking()
                .AsQueryable();

            // 3) Aplicăm filtrarea după Author, dacă e selectat în dropdown
            if (AuthorID.HasValue)
            {
                booksIQ = booksIQ.Where(b => b.AuthorID == AuthorID);
            }

            // 4) Obținem lista de cărți (ordonată frumos)
            BookData.Books = await booksIQ
                .OrderBy(b => b.Title)
                .ToListAsync();

            // 5) Dacă ai selectat o carte (id în querystring), pregătim categoriile acelei cărți pentru afișare
            if (id.HasValue)
            {
                BookID = id;
                var selectedBook = BookData.Books.FirstOrDefault(b => b.ID == id.Value);
                if (selectedBook != null)
                {
                    BookData.Categories = selectedBook.BookCategories
                        .Select(bc => bc.Category!)
                        .OrderBy(c => c.CategoryName)
                        .ToList();
                }
            }

            // 6) Dacă vrei și filtrare după categorie (opțional):
            if (categoryID.HasValue)
            {
                // păstrăm doar cărțile care au categoria respectivă
                BookData.Books = BookData.Books
                    .Where(b => b.BookCategories.Any(bc => bc.CategoryID == categoryID.Value))
                    .ToList();
            }
        }
    }
}
