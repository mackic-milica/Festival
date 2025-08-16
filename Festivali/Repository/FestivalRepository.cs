using Festivali.Interface;
using Festivali.Models;
using System.Linq;
using System;
using Microsoft.EntityFrameworkCore;

namespace Festivali.Repository
{
    public class FestivalRepository : IFestivalRepository
    {
        private readonly AppDbContext _appDbContext; // ova metoda je privatna, ne mogu joj promeniti vrednost kasnije zbog readonly jer moze biti dodeljena samo jednom u konstruktoru
        public FestivalRepository(AppDbContext appDbContext) // zapravo ove tri linije koda mi omogucavaju da pristupim iz drugih metoda bazi podataka jer je napravljena instanca sa appdbcontext
        {
            _appDbContext = appDbContext;
        }
        public void Add(Festival festival)
        {
        _appDbContext.Festivals.Add(festival);
        _appDbContext.SaveChanges();
            
        }

        public void Delete(Festival festival)
        {
            _appDbContext.Festivals.Remove(festival);
            _appDbContext.SaveChanges();
        }

        public IQueryable<Festival> GetAll()
        {
            return _appDbContext.Festivals.AsQueryable().Include(x => x.Place).OrderByDescending(x => x.TicketPrice); //Vracanje svih festivala sa ucitanim mestom po ceni karte opadajuce
        }

        public Festival GetById(int id)
        {
            return _appDbContext.Festivals.FirstOrDefault(p => p.Id == id);
        }

        public IQueryable<Festival> GetFestivalByPlaceId(int placeId)
        {
            return _appDbContext.Festivals.AsQueryable().Include(x => x.Place)
                 .Where(festival => festival.PlaceId == placeId);
            //GET api/festivali/lokacije?mesto=[vrednost] - reuzimanje svih
            //festivala koji se nalaze u mestu ciji id ima prosledjenu vrednost;
        }

        public IQueryable<Festival> GetFestivalByPrice(decimal price)
        {
            return _appDbContext.Festivals.AsQueryable().Include(x => x.Place)
             .Where(festival => festival.TicketPrice < price).OrderByDescending(x => x.Name);
            //GET api/festivali/trazi?cena=[vrednost] - preuzimanje vestivala cija je cena karte manja od
            //prosledje´ne vrednosti, sortirani po nazivu opadajuce;
        }

    

        public IQueryable<Festival> PostFestivalByRangeYear(int start, int end)
        {
            return _appDbContext.Festivals.AsQueryable().Include(x => x.Place)
                .Where(festival => festival.YearOfFirstFestival > start && festival.YearOfFirstFestival < end).OrderBy(festival => festival.YearOfFirstFestival);
            //POST api/festivali/ pretraga - preuzimanja svih festivala cija je godina prvog
            //odrzavanja festivala izmedju dve unete vrednosti (start i kraj, sortiranih po 
            //godini prvog odrzavanja festivala rastue;
        }

        public void Update(Festival festival)
        {
            _appDbContext.Entry(festival).State =EntityState.Modified;
            try
            {
                _appDbContext.SaveChanges();
            }
            catch (DbUpdateConcurrencyException)
            {
                throw;
            }
        }
    }
}
