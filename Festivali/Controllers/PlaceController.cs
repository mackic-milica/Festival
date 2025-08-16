using AutoMapper;
using Festivali.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using Festivali.Interface;
using Festivali.Repository;

namespace Festivali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlaceController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IPlaceRepository _placeRepository;
        private readonly IFestivalRepository _festivalRepository;

        public PlaceController(IPlaceRepository placeRepository, IMapper mapper, IFestivalRepository festivalRepository)
        {
            _placeRepository = placeRepository;
            _mapper = mapper;
            _festivalRepository = festivalRepository;
        }
        [HttpGet]
        public IActionResult GetMesta()
        {
            return Ok(_placeRepository.GetAll().ToList());
        }
        [HttpGet("{id}")]
        public IActionResult GetMesto(int id)
        {
            var mesto = _placeRepository.GetById(id);

            if (mesto == null)
            {
                return NotFound();
            }

            return Ok(mesto);
        }

        [HttpGet]
        [Route("/api/mesta/trazi")]
        public IActionResult GetProjekatIzvestaj(int value)
        {
            return Ok(_placeRepository.GetPlaceByZIPCodeLessThanValue(value));
        }
        [HttpGet]
        [Route("/api/prosek")]
        public IActionResult GetProjekatProsekCena()
        {
            return Ok(_placeRepository.GetPlaceWitAveragePrice());
        }
    }
}

