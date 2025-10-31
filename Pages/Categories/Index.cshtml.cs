using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Sebastian_Ioana_Lab2.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2Context _context;

        public IndexModel(Sebastian_Ioana_Lab2Context context)
        {
            _context = context;
        }

        public CategoryIndexData CategoryData { get; set; } = new CategoryIndexData();

        public int? CategoryID { get; set; }

        public async Task OnGetAsync(int? id)
        {
           
            CategoryData.Categories = await _context.Category
                .Include(c => c.BookCategories)
                    .ThenInclude(bc => bc.Book)
                        .ThenInclude(b => b.Author)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            
            if (id != null)
            {
                CategoryID = id.Value;
                var selectedCategory = CategoryData.Categories
                    .FirstOrDefault(c => c.ID == id.Value);

                if (selectedCategory != null)
                {
                    CategoryData.Books = selectedCategory.BookCategories
                        .Select(bc => bc.Book!)
                        .OrderBy(b => b.Title)
                        .ToList();
                }
            }
        }
    }
}
