using Festivali.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Festivali.Interface;
using Festivali.Models;

namespace Festivali.Repository
{
    public class PlaceRepository : IPlaceRepository
    {
        private readonly AppDbContext _context;
        public PlaceRepository(AppDbContext context)
        {
            this._context = context;
        }
        public IQueryable<Place> GetAll()
        {
            return _context.Places;
        }

        public IQueryable<Place> Get(int value)
        {
            return _context.Places.AsQueryable()
                .Where(place => place.ZIPCode < value).OrderBy(x => x.ZIPCode);

            //GET api/ mesta / trazi ? kod ={ vrednost}􀀠 -preuzimanje svih mesta čiji je
            //poštanski kod manji od prosleđene vrednosti, soritranih po poštanskom
            //kodu rastuće;
        }

        public IQueryable<Place> GetPlaceByZIPCodeLessThanValue(int value)
        {
            return _context.Places.AsQueryable()
               .Where(place => place.ZIPCode < value).OrderBy(x => x.ZIPCode);

            //GET api/ mesta / trazi ? kod ={ vrednost}􀀠 -preuzimanje svih mesta čiji je
            //poštanski kod manji od prosleđene vrednosti, soritranih po poštanskom
            //kodu rastuće;
        }

        Place IPlaceRepository.GetById(int id)
        {
            return _context.Places.FirstOrDefault(p => p.Id == id);
        }

        public List<PlaceWithAveragePriceDTO> GetPlaceWitAveragePrice()
        {
            return _context.Places
           .Select(p => new PlaceWithAveragePriceDTO()
           {
               Id = p.Id,
               Name = p.Name,
               ZIPCode = p.ZIPCode,
               AveragePriceTicket = p.Festivals.Average(f => f.TicketPrice),
           })
           .OrderByDescending(x => x.AveragePriceTicket)
           .ToList();
            //GET api/ prosek - preuzimanje prosečnih cena karata za svako mesto
            //(prosek cena festivala koji se nalaze u nekom mestu), sortirano u
            //opadajućem redosledu prema vrednosti prosečne cene;
        }
    }
}