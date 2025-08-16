using System.ComponentModel.DataAnnotations;

namespace Festivali.Models
{
    public class Place
    {
       public int Id { get; set; }

        [Required]//mora imati vrednost, ne sme biti prazno
        [MinLength(2)]      
        public string Name { get; set; }

       
        
        public int ZIPCode { get; set; }

        public ICollection<Festival> Festivals { get; set; } //jedno mesto moze imati mnogo festivala


    }
}
