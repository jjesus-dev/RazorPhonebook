using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPhonebook.Data;
using RazorPhonebook.Models;

namespace RazorPhonebook.Pages.People
{
    public class DetailsModel : PageModel
    {
        private readonly RazorPhonebook.Data.PhonebookContext _context;

        public DetailsModel(RazorPhonebook.Data.PhonebookContext context)
        {
            _context = context;
        }

        public Person Person { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var person = await _context.People
                .Include(p => p.Phones)
                //.ThenInclude(ph => ph.CategoryId)
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);


            if (person == null)
            {
                return NotFound();
            }
            else
            {
                Person = person;
            }
            return Page();
        }
    }
}
