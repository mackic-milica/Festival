using Festivali.Models;

namespace Festivali.Interface
{
    public interface IPlaceRepository
    {
        IQueryable<Place> GetAll();
        Place GetById (int id); 
        IQueryable<Place> GetPlaceByZIPCodeLessThanValue (int value);
        List<PlaceWithAveragePriceDTO> GetPlaceWitAveragePrice();

    }
}
