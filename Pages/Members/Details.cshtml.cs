using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Sebastian_Ioana_Lab2.Data;
using Sebastian_Ioana_Lab2.Models;
using Microsoft.AspNetCore.Authorization;


namespace Sebastian_Ioana_Lab2.Pages.Members
{
    [Authorize(Roles = "Admin")]
    public class DetailsModel : PageModel
    {
        private readonly Sebastian_Ioana_Lab2.Data.Sebastian_Ioana_Lab2Context _context;

        public DetailsModel(Sebastian_Ioana_Lab2.Data.Sebastian_Ioana_Lab2Context context)
        {
            _context = context;
        }

        public Member Member { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var member = await _context.Member.FirstOrDefaultAsync(m => m.ID == id);
            if (member == null)
            {
                return NotFound();
            }
            else
            {
                Member = member;
            }
            return Page();
        }
    }
}
