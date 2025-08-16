namespace Festivali.Models
{
    public class PlaceWithAveragePriceDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ZIPCode {get; set;}
        public decimal AveragePriceTicket { get; set;}

    }
}
