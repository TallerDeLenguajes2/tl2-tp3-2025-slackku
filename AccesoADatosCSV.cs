using System.Text.Json;
using System.Text.Json.Serialization;
using EspacioCadete;
using EspacioCadeteria;

namespace EspacioAccesoDatos
{

    public class AccesoADatosCSV : IAccesoADatos
    {

        public List<Cadete> CargarCadeteDeArchivo(string nombreArchivo)
        {
            List<Cadete> listaCadete = new();
            string currentDirectory = Directory.GetCurrentDirectory();
            if (currentDirectory.Contains("bin" + Path.DirectorySeparatorChar))
            {
                currentDirectory = Directory.GetParent(currentDirectory).Parent.Parent.FullName;
            }
            string filePathCadetes = Path.Combine(currentDirectory, nombreArchivo);
            bool some = File.Exists(filePathCadetes);
            if (File.Exists(filePathCadetes))
            {
                using (var reader = new StreamReader(filePathCadetes))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        bool isConverted = int.TryParse(values[0], out int id);
                        if (!isConverted) { throw new FormatException(); }
                        string nombre = values[1];
                        string direccion = values[2];
                        string telefono = values[3];
                        listaCadete.Add(new Cadete(id, nombre, direccion, telefono));
                    }
                }
            }
            return listaCadete;
        }

        public Cadeteria CargarCadeteriaDeArchivo(string fullPath)
        {
            Cadeteria cadeteria = new();

            if (File.Exists(fullPath))
            {
                using (var reader = new StreamReader(fullPath))
                {
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var values = line.Split(',');
                        cadeteria.Nombre = values[0];
                        cadeteria.Telefono = values[1];
                    }
                }
            }
            return cadeteria;
        }
    }


}