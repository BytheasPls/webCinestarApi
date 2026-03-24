using webCineStarApi.Data;
using webCineStarApi.Models;
using Microsoft.Extensions.Configuration;

namespace webCineStarApi.Controllers.DAO
{
    public class DaoPelicula
    {
        private readonly clsDB _db;

        public DaoPelicula(IConfiguration config)
        {
            string cadena = config.GetConnectionString("cnCineStar");
            _db = new clsDB(cadena);
        }

        public List<Pelicula> GetVerPeliculas(int id)
        {
            return new Pelicula().getList(_db.getRegistros("sp_getPeliculas " + id));
        }

        public Pelicula GetVerPelicula(int id)
        {
            return new Pelicula(_db.getRegistro("sp_getPelicula " + id));
        }
    }
}
