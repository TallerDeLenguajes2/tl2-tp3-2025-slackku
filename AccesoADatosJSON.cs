using System.Text.Json;
using System.Text.Json.Serialization;
using EspacioCadete;
using EspacioCadeteria;

namespace EspacioAccesoDatos
{

    public class AccesoADatosJSON : IAccesoADatos
    {

        public List<Cadete> CargarCadeteDeArchivo(string fullPath)
        {
            List<Cadete> listaCadete = new();
            if (File.Exists(fullPath))
            {
                string contenidoLeido;
                using (StreamReader streamReader = new StreamReader(fullPath))
                {
                    contenidoLeido = streamReader.ReadToEnd();
                }
                listaCadete = JsonSerializer.Deserialize<List<Cadete>>(contenidoLeido);
            }
            else
            {
                DataBreeder db = new DataBreeder();
                db.crearJsonCadete(fullPath);
                listaCadete = CargarCadeteDeArchivo(fullPath);
            }
            return listaCadete;
        }

        public Cadeteria CargarCadeteriaDeArchivo(string fullPath)
        {
            Cadeteria cadeteria = new();
            if (File.Exists(fullPath))
            {
                string contenidoLeido;
                using (StreamReader streamReader = new StreamReader(fullPath))
                {
                    contenidoLeido = streamReader.ReadToEnd();
                }
                cadeteria = JsonSerializer.Deserialize<Cadeteria>(contenidoLeido);
            }
            else
            {
                DataBreeder db = new DataBreeder();
                db.crearJsonCadeteria(fullPath);
                cadeteria = CargarCadeteriaDeArchivo(fullPath);
            }
            return cadeteria;
        }
    }

    public enum ExtensionArchivo
    {
        csv,
        json
    }
}