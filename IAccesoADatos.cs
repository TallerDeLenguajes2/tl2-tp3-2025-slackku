using EspacioCadete;
using EspacioCadeteria;
namespace EspacioAccesoDatos
{
    interface IAccesoADatos
    {
        public List<Cadete> CargarCadeteDeArchivo(string nombreArchivo);
        public Cadeteria CargarCadeteriaDeArchivo(string nombreArchivo);
    }
}