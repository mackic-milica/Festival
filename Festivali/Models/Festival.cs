using System.ComponentModel.DataAnnotations;

namespace Festivali.Models
{
    public class Festival
    {
        public int Id { get; set; }
        [Required]
        [MinLength(2)]
        public string Name { get; set; }
        [Required]
        [Range(0,double.MaxValue)]
        public decimal TicketPrice { get; set; }
        [Required]
        [Range(1951,2017)]
        public int YearOfFirstFestival { get; set; }
        public int PlaceId { get; set; } // foreign key ili ti strani kljuc - cuva id mesta na kojem su se festivali odrzavali,
                                         // pomaze mi da radim upite i setujem mesta samo preko id bez potrebe da ucitavam
                                         // ceo objekat place
        public Place Place { get; set; } // omogucava da lakse pristupim celom objektu

    }
}
