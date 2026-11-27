using System.Data.Entity.Migrations;
using System.Linq;
using EfTapshiriqlar.Library;

namespace EfTapshiriqlar.Migrations.Library
{
    internal sealed class Configuration : DbMigrationsConfiguration<LibraryContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            MigrationsDirectory = @"Migrations\Library";
        }

        protected override void Seed(LibraryContext context)
        {
            context.Authors.AddOrUpdate(a => a.FullName,
                new Author { FullName = "Nizami Gəncəvi", Country = "Azərbaycan" },
                new Author { FullName = "Fyodor Dostoyevski", Country = "Rusiya" },
                new Author { FullName = "George Orwell", Country = "Böyük Britaniya" }
            );
            context.SaveChanges();

            var nizami = context.Authors.First(a => a.FullName == "Nizami Gəncəvi");
            var dostoyevski = context.Authors.First(a => a.FullName == "Fyodor Dostoyevski");
            var orwell = context.Authors.First(a => a.FullName == "George Orwell");

            context.Books.AddOrUpdate(b => b.Title,
                new Book { Title = "Xosrov və Şirin", Price = 18.50m, AuthorId = nizami.AuthorId },
                new Book { Title = "Leyli və Məcnun", Price = 16.00m, AuthorId = nizami.AuthorId },
                new Book { Title = "Cinayət və Cəza", Price = 22.00m, AuthorId = dostoyevski.AuthorId },
                new Book { Title = "İdiot", Price = 20.50m, AuthorId = dostoyevski.AuthorId },
                new Book { Title = "1984", Price = 15.00m, AuthorId = orwell.AuthorId },
                new Book { Title = "Heyvanıstan", Price = 12.50m, AuthorId = orwell.AuthorId }
            );

            context.Members.AddOrUpdate(m => m.Email,
                new Member { FullName = "Əli Məmmədov", Email = "ali@library.az" },
                new Member { FullName = "Aysel Həsənova", Email = "aysel@library.az" },
                new Member { FullName = "Rəşad Kərimov", Email = "reshad@library.az" }
            );
        }
    }
}
