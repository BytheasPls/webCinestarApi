using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc;
using webCineStarApi.Controllers.DAO;
using webCineStarApi.Models;

namespace webCineStarApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CineStarController : ControllerBase
    {
        private readonly DaoCine _daoCine;
        private readonly DaoPelicula _daoPelicula;

        public CineStarController(IConfiguration config)
        {
            _daoCine = new DaoCine(config);
            _daoPelicula = new DaoPelicula(config);
        }

        [HttpGet("cines")]
        public IActionResult GetCines()
        {
            var lista = _daoCine.GetVerCines();
            return lista != null ? Ok(lista) : NotFound("No se encontraron cines.");
        }

        [HttpGet("cines/{id}")]
        public IActionResult GetCine(int id)
        {
            var cine = _daoCine.GetVerCine(id);
            return cine != null ? Ok(cine) : NotFound("Cine no encontrado.");
        }

        [HttpGet("peliculas/{id}")]
        public IActionResult GetPeliculas(int id)
        {
            var lista = _daoPelicula.GetVerPeliculas(id);
            return lista != null ? Ok(lista) : NotFound("No hay películas en esta categoría.");
        }

        [HttpGet("pelicula/{id}")]
        public IActionResult GetPelicula(int id)
        {
            var pelicula = _daoPelicula.GetVerPelicula(id);
            return pelicula != null ? Ok(pelicula) : NotFound("Película no encontrada.");
        }
    }
}
