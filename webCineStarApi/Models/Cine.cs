namespace webCineStarApi.Models
{
    public class Cine
    {
        public int IdCine { get; set; }
        public string RazonSocial { get; set; }
        public int Salas { get; set; }
        public int IdDistrito { get; set; }
        public string Direccion { get; set; }
        public string Telefonos { get; set; }
        public bool Eliminado { get; set; }
        public bool Valido { get; set; }
        public string Detalle { get; set; }

        public List<CineTarifa> Tarifas { get; set; }
        public List<CinePelicula> Peliculas { get; set; }

        public Cine() { }

        public Cine(string[] aRegistro)
        {
            setRegistro(aRegistro);
        }

        public void setRegistro(string[] aRegistro)
        {
            Valido = aRegistro != null;
            if (!Valido) return;

            IdCine = int.Parse(aRegistro[0]);
            RazonSocial = aRegistro[1];
            Salas = int.Parse(aRegistro[2]);
            IdDistrito = int.Parse(aRegistro[3]);
            Direccion = aRegistro[4];
            Telefonos = aRegistro[5];
            Detalle = aRegistro[6];

        }

        public List<Cine> getList(string[][] mRegistros)
        {
            if (mRegistros == null) return null;

            List<Cine> lstCine = new List<Cine>();
            foreach (string[] aRegistro in mRegistros)
            {
                lstCine.Add(new Cine(aRegistro));
            }
            return lstCine;

        }

    }
}