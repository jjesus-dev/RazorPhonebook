using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using RazorPhonebook.Data;
using RazorPhonebook.Models;

namespace RazorPhonebook.Pages.People
{
    public class CreateModel : PageModel
    {
        private readonly RazorPhonebook.Data.PhonebookContext _context;

        public CreateModel(RazorPhonebook.Data.PhonebookContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Person Person { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            var emptyPerson = new Person();

            if (await TryUpdateModelAsync<Person>(
                emptyPerson, "person",
                p => p.FirstName, p => p.LastName, p => p.NickName, p => p.Age))
            {
                _context.People.Add(emptyPerson);
                await _context.SaveChangesAsync();

                return RedirectToPage("./Index");
            }

            return Page();
        }
    }
}
