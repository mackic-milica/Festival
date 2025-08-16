using AutoMapper;
using AutoMapper.QueryableExtensions;
using Festivali.Interface;
using Festivali.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using Festivali.Interface;
using Festivali.Models;
using Festivali.Repository;

namespace Festivali.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FestivaliController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IPlaceRepository _placeRepository;
        private readonly IFestivalRepository _festivalRepository;

        public FestivaliController(IPlaceRepository placeRepository, IMapper mapper, IFestivalRepository festivalRepository)
        {
            _placeRepository = placeRepository;
            _mapper = mapper;
            _festivalRepository = festivalRepository;
        }

        [HttpGet]
        public IActionResult GetFestivali()
        {
            return Ok(_festivalRepository.GetAll().AsQueryable().Include(p => p.Place).ProjectTo<FestivalDTO>(_mapper.ConfigurationProvider).OrderByDescending(x => x.TicketPrice).ToList());
        }
        [HttpGet("{id}")]
        public IActionResult GetFestival(int id)
        {
            var festival = _festivalRepository.GetById(id);

            if (festival == null)
            {
                return NotFound();
            }

            return Ok(festival);
        }
        [HttpPost]
        public IActionResult PostFestival(Festival festival)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _festivalRepository.Add(festival);
            return CreatedAtAction("GetFestival", new { id = festival.Id }, festival);
        }
        [HttpPut("{id}")]
        public IActionResult PutFestival(int id, Festival festival)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != festival.Id)
            {
                return BadRequest();
            }

            try
            {
                _festivalRepository.Update(festival);
            }
            catch
            {
                return BadRequest();
            }

            return Ok(festival);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFestival(int id)
        {
            var festival = _festivalRepository.GetById(id);
            if (festival == null)
            {
                return NotFound();
            }

            _festivalRepository.Delete(festival);
            return NoContent();
        }
        [HttpPost]
        [Route("/api/festivali/pretraga")]
        public IActionResult PostPretragaByRangeYear(int start, int end)
        {
            return Ok(_festivalRepository.PostFestivalByRangeYear(start, end).Include(p => p.Place).ProjectTo<FestivalDTO>(_mapper.ConfigurationProvider).OrderBy(x => x.YearOfFirstFestival).ToList());
        }
        [HttpGet]
        [Route("/api/festivali/trazi")]
        public IActionResult GetFestivalByPrice(decimal value)
        {
            return Ok(_festivalRepository.GetFestivalByPrice(value).Include(p => p.Place).ProjectTo<FestivalDTO>(_mapper.ConfigurationProvider).OrderByDescending(x => x.Name).ToList());
        }

        [HttpGet]
        [Route("/api/festivali/lokacije")]
        public IActionResult GetFestivalByPlaceId(int placeId)
        {
            return Ok(_festivalRepository.GetFestivalByPlaceId(placeId).Include(p => p.Place).ProjectTo<FestivalDTO>(_mapper.ConfigurationProvider).ToList());
        }
    }
}

