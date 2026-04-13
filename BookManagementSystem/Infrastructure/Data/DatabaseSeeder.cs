using BookManagementSystem.Domain.Model;
using BookManagementSystem.Infrastructure.Context;

namespace BookManagementSystem.Infrastructure.Data
{
    public static class DatabaseSeeder
    {

        public static async Task SeedAsync(ApplicationDbContext context)
        {
            if (context.Authors.Any())
            {
                return;
            }

            var author = new List<Author>
            {
                new()
                {
                  Id = Guid.NewGuid(),
                  Name = "Martin C. Robert",
                  Biography = "Software Engineer And Author."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Eric A. Henry",
                    Biography = "Software Developer And Consultant, known for his good works."
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "George M. Joseph",
                    Biography = "Author And a Business Man, known all over the country."
                }
            };

            context.Authors.AddRange(author);

            var book = new List<Book>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Clean Code",
                    AuthorId = author[0].Id,
                    Description = "This is a guide to writing a very clean code.",
                    PublicationDate = DateTime.Now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Refactoring",
                    AuthorId = author[0].Id,
                    Description = "A complete guide on code refactoring.",
                    PublicationDate = DateTime.Now
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Title = "Clean Architecture",
                    AuthorId = author[1].Id,
                    Description = "A crash course on Clean Architecture.",
                    PublicationDate = DateTime.Now
                }
            };

            context.Books.AddRange(book);
            await context.SaveChangesAsync();
        }
    }
}
