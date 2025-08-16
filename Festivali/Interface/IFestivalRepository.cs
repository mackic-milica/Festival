using Festivali.Models;
using System.Linq;

namespace Festivali.Interface
{
    public interface IFestivalRepository
    {
        IQueryable<Festival> GetAll(); //IQueryable koristiš kad želiš da izgradiš upit koji će se izvršiti kasnije, često nad bazom podataka.
        //Omogućava da se izvršavanje upita optimizuje, jer se šalje kompletan zahtev bazi, a ne svi podaci pa filter u kodu.
        Festival GetById(int id);
        void Add(Festival festival);
        void Update(Festival festival);
        void Delete (Festival festival);
        IQueryable<Festival> PostFestivalByRangeYear(int start, int end);
        IQueryable<Festival> GetFestivalByPrice (decimal price);
        IQueryable<Festival> GetFestivalByPlaceId (int placeId);
        
    }
}
