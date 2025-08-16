using System;

namespace Festivali.Models
{
    public class FestivalDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal TicketPrice { get; set; }
        public int YearOfFirstFestival { get; set; }
        public string PlaceName { get; set; }
        public int PlaceId { get; set; }


        public override bool Equals(object obj) //Mora da stoje dva jednako jer sistem izbacuje gresku da koristim logicki operator && koji ocekuje dva bool izraza, a putem == mi vrednosti poredimo, a sa jednim = dobavljamo vrednosti
        {
            return obj is FestivalDTO dTO &&
                Id == dTO.Id && 
                Name == dTO.Name &&
                TicketPrice == dTO.TicketPrice &&
                YearOfFirstFestival == dTO.YearOfFirstFestival && 
                PlaceName == dTO.PlaceName &&
                PlaceId == dTO.PlaceId;
        
       }
        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, TicketPrice, YearOfFirstFestival,PlaceName, PlaceId);
        }
    }
}
