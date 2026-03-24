using webCineStarApi.Data;
using webCineStarApi.Models;

namespace webCineStarApi.Controllers.DAO
{
    public class DaoCine
    {
        private readonly clsDB _db;

        public DaoCine(IConfiguration config)
        {
            string cadena = config.GetConnectionString("cnCineStar");
            _db = new clsDB(cadena);
        }

        public List<Cine> GetVerCines()
        {
            return new Cine().getList(_db.getRegistros("sp_getCines"));
        }

        public Cine GetVerCine(int idCine)
        {
            Cine cine = new Cine();
            cine.setRegistro(_db.getRegistro("sp_getCine " + idCine));

            cine.Tarifas = new CineTarifa().getList(_db.getRegistros("sp_getCineTarifas " + idCine));
            cine.Peliculas = new CinePelicula().getList(_db.getRegistros("sp_getCinePeliculas " + idCine));

            return cine;
        }
    }
}
