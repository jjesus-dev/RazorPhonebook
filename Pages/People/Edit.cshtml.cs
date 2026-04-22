using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RazorPhonebook.Data;
using RazorPhonebook.Models;

namespace RazorPhonebook.Pages.People
{
    public class EditModel : PageModel
    {
        private readonly RazorPhonebook.Data.PhonebookContext _context;

        public EditModel(RazorPhonebook.Data.PhonebookContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Person Person { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var person =  await _context.People.FindAsync(id);
            
            if (person == null)
            {
                return NotFound();
            }
            Person = person;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync(int id)
        {
            var personToUpdate = await _context.People.FindAsync(id);

            if (personToUpdate == null)
            {
                return NotFound();
            }

            if (await TryUpdateModelAsync<Person>(
                personToUpdate, "person",
                p => p.FirstName, p => p.LastName, p => p.NickName, p => p.Age))
            {
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            return Page();
        }

        private bool PersonExists(int id)
        {
            return _context.People.Any(e => e.Id == id);
        }
    }
}
