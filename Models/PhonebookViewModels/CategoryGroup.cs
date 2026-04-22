using System.ComponentModel.DataAnnotations;

namespace RazorPhonebook.Models.PhonebookViewModels
{
    public class CategoryGroup
    {
        public int? Category { get; set; }
        public int PersonCount { get; set; }
    }
}