using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLYMOVIE.APPLICATION.GenereService;
using SLYMOVIE.CORE.DTOs.Moive;
using SLYMOVIE.CORE.Interfaces.Movie;

namespace SLYMOVIE.Controllers
{
    [Route("[controller]")]
    [ApiController]
    [Authorize]
    public class MovieController : ControllerBase
    {
        private readonly IGenereService _genere;

        public MovieController(IGenereService genere)
        {
            _genere = genere;
        }
        [HttpGet("Generes")]
        public async Task<IActionResult> GetGeneres()
        {
            var generes = await _genere.GetGeneresAsync();
            return generes.IsSuccess ? Ok(generes) : BadRequest(generes);
        }

        [HttpPost]
        public async Task<IActionResult> Add(MovieDTO dto)
        {
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id)
        {
            return Ok();
        }
    }
}
