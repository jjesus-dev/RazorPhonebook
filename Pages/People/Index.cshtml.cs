using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using RazorPhonebook.Data;
using RazorPhonebook.Models;

namespace RazorPhonebook.Pages.People
{
    public class IndexModel : PageModel
    {
        private readonly RazorPhonebook.Data.PhonebookContext _context;
        private readonly IConfiguration Configuration;

        public IndexModel(RazorPhonebook.Data.PhonebookContext context,
            IConfiguration configuration)
        {
            _context = context;
            Configuration = configuration;
        }

        public string NameSort { get; set; }
        public string AgeSort { get; set; }
        public string CurrentFilter { get; set; }
        public string CurrentSort { get; set; }

        public PaginatedList<Person> People { get; set; }

        public async Task OnGetAsync(string sortOrder, string searchString,
            string currentFilter, int? pageIndex)
        {
            CurrentSort = sortOrder;
            NameSort = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            AgeSort = sortOrder == "Age" ? "age_desc" : "Age";

            if (searchString != null)
            {
                pageIndex = 1;
            }
            else
            {
                searchString = currentFilter;
            }

            CurrentFilter = searchString;

            IQueryable<Person> peopleIQ = from p in _context.People
                select p;

            if (!String.IsNullOrEmpty(searchString))
            {
                peopleIQ = peopleIQ.Where(p => p.LastName.Contains(searchString)
                    || p.FirstName.Contains(searchString));
            }

            switch (sortOrder)
            {
                case "name_desc":
                    peopleIQ = peopleIQ.OrderByDescending(p => p.LastName);
                    break;
                case "Age":
                    peopleIQ = peopleIQ.OrderBy(p => p.Age);
                    break;
                case "age_desc":
                    peopleIQ = peopleIQ.OrderByDescending(p => p.Age);
                    break;
                default:
                    peopleIQ = peopleIQ.OrderBy(p => p.LastName);
                    break;
            }

            var pageSize = Configuration.GetValue("PageSize", 4);
            People = await PaginatedList<Person>.CreateAsync(
                peopleIQ.AsNoTracking(), pageIndex ?? 1, pageSize);
        }
    }
}
