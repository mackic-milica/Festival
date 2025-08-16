using AutoMapper;

namespace Festivali.Models
{
    public class FestivalProfile : Profile
    {
        public FestivalProfile() { 
        CreateMap<Festival, FestivalDTO>();
        }
    }
}
