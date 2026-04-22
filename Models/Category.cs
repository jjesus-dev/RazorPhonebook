using System.ComponentModel.DataAnnotations;

namespace RazorPhonebook.Models
{
    public enum CatName
    {
        Home, Job, Mobile
    }

    public class Category
    {
        public int Id { get; set; }
        [DisplayFormat(NullDisplayText = "No category")]
        public CatName? CatName { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}