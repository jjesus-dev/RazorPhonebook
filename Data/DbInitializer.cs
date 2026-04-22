using RazorPhonebook.Models;

namespace RazorPhonebook.Data
{
    public class DbInitializer
    {
        public static void Initialize(PhonebookContext context)
        {
            // If People exists the db has been seeded.
            if (context.People.Any())
            {
                return;
            }

            var people = new Person[]
            {
                new Person{ FirstName = "Emily", LastName = "Johnson", NickName = "emilys", Age = 29 },
                new Person{ FirstName = "Michael", LastName = "Williams", NickName = "michaelw", Age = 36 },
                new Person{ FirstName = "Sophia", LastName = "Brown", NickName = "sophiab", Age = 43 },
                new Person{ FirstName = "James", LastName = "Davis", NickName = "jamesd", Age = 46 },
                new Person{ FirstName = "Emma", LastName = "Miller", NickName = "emmaj", Age = 31 },
                new Person{ FirstName = "Olivia", LastName = "Wilson", NickName = "oliviaw", Age = 23 },
            };

            context.People.AddRange(people);
            context.SaveChanges();

            var categories = new Category[]
            {
                new Category{ CatName = CatName.Home },
                new Category{ CatName = CatName.Job },
                new Category{ CatName = CatName.Mobile }
            };

            context.Categories.AddRange(categories);
            context.SaveChanges();

            var phones = new Phone[]
            {
                new Phone{ Number = "+81 965-431-3024", CategoryId = 1, PersonId = 1 },
                new Phone{ Number = "+49 258-627-6644", CategoryId = 1, PersonId = 2 },
                new Phone{ Number = "+81 210-652-2785", CategoryId = 1, PersonId = 3 },
                new Phone{ Number = "+49 614-958-9364", CategoryId = 3, PersonId = 4 },
                new Phone{ Number = "+91 759-776-1614", CategoryId = 2, PersonId = 5 },
                new Phone{ Number = "+91 607-295-6448", CategoryId = 1, PersonId = 6 },
                new Phone{ Number = "+91 607-245-6718", CategoryId = 2, PersonId = 3 },
                new Phone{ Number = "+81 210-123-2519", CategoryId = 3, PersonId = 1 }
            };

            context.Phones.AddRange(phones);
            context.SaveChanges();
        }
    }
}