using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using RazorPhonebook.Data;
using RazorPhonebook.Models.PhonebookViewModels;

namespace RazorPhonebook.Pages
{
    public class AboutModel : PageModel
    {
        private readonly PhonebookContext _context;

        public AboutModel(PhonebookContext context)
        {
            _context = context;
        }

        public IList<CategoryGroup> Phones { get; set; }

        public async Task OnGetAsync()
        {
            IQueryable<CategoryGroup> data =
                from phone in _context.Phones
                group phone by phone.CategoryId into categoryGroup
                select new CategoryGroup()
                {
                    Category = categoryGroup.Key,
                    PersonCount = categoryGroup.Count()
                };

            Phones = await data.AsNoTracking().ToListAsync();
        }
    }
}