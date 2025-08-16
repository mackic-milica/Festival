using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlTypes;
using System.Reflection.Emit;

namespace Festivali.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public DbSet<Place> Places { get; set; }
        public DbSet<Festival> Festivals { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { } //konstruktor klase AppDbContext, i koristi se da bi EF Core mogao da:
                                                                                        //Dobije informacije o konekciji sa bazom(npr.connection string, provider – SQL Server, SQLite itd.)
                                                                                        //Ispravno konfiguriše bazu kad pokreneš aplikaciju

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Place>().HasData(
    new Place() { Id = 1, Name= "Novi Sad", ZIPCode = 12345 },
    new Place() { Id = 2, Name = "Beograd", ZIPCode = 23456 },
    new Place() { Id = 3, Name = "Nis", ZIPCode = 78910 }
);
            builder.Entity<Festival>().HasData(
                new Festival() { Id = 1, Name = "Exit", TicketPrice = 8000.00M, YearOfFirstFestival = 2000, PlaceId = 1 },
                new Festival() { Id = 2, Name = "BeogradskiFestival", TicketPrice = 1000.00M, YearOfFirstFestival = 2010, PlaceId = 2 },
                new Festival() { Id = 3, Name = "Idemo Nis", TicketPrice = 5000.00M, YearOfFirstFestival = 1980, PlaceId = 3 },
                new Festival() { Id = 4, Name = "Festival123", TicketPrice = 6000.00M, YearOfFirstFestival = 1991, PlaceId = 2 },
                new Festival() { Id = 5, Name = "Kobasicijada", TicketPrice = 10000.00M, YearOfFirstFestival = 2007, PlaceId = 1 }
            );


            base.OnModelCreating(builder);
        }

    }
}









// Kažeš Entity Framework-u:"Moja baza treba da uključi sve što ASP.NET Identity koristi (korisnici, lozinke, uloge...),
// i uz to još i moje dodatne tabele."
/*ASP.NET automatski zna da treba da napravi sve Identity tabele, kao što su:

AspNetUsers

AspNetRoles

AspNetUserRoles

AspNetUserTokens

AspNetUserClaims

itd.*/