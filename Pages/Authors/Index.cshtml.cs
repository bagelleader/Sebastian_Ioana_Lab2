using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;

namespace Sebastian_Ioana_Lab2.Pages.Authors
{
    public class IndexModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2.Data.Sebastian_Ioana_Lab2Context _context;

        public IndexModel(Sebastian_Ioana_Lab2.Data.Sebastian_Ioana_Lab2Context context)
        {
            _context = context;
        }

        public IList<Author> Author { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Author = await _context.Author.ToListAsync();
        }
    }
}
