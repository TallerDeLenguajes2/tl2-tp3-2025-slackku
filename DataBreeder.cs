using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EspacioAccesoDatos;
using EspacioCadete;
using EspacioCadeteria;
using EspacioCliente;
using EspacioPedido;

public class DataBreeder
{
    List<string> nombresPersonas = new List<string> { "Jorge", "Carlos", "Pepe", "Alberto", "Yamal", "Jose", "Sebastian" };
    List<string> nombresCalle = new List<string> { "La Esquina", "La no Esquina", "Calle Plaza" };
    List<string> nombresCadeteria = new List<string> { "La mejor Cadeteria", "La peor Cadeteria", "Gran Cadeteria" };
    // No se guarda el nombre del pedido :P
    // List<string> nombresPedido = new List<string> { "Sanguche", "No Sanguche", "Zanahoria" };

    // Precios random
    public void BreedDataCadete(ExtensionArchivo extA)
    {
        string file = "datosCadetes.";
        file += extA.ToString();
        string path = $"{Environment.CurrentDirectory}\\{file}";
        switch (extA)
        {
            case ExtensionArchivo.csv:
                CadeteToCsv(path);
                break;
            case ExtensionArchivo.json:
                crearJsonCadete(path);
                break;
        }
    }

    public void BreedDataCadeteria(ExtensionArchivo extA)
    {
        string file = "datosCadeteria.";
        file += extA.ToString();
        string currentDirectory = Directory.GetCurrentDirectory();
        if (currentDirectory.Contains("bin" + Path.DirectorySeparatorChar))
        {
            currentDirectory = Directory.GetParent(currentDirectory).Parent.Parent.FullName;
        }
        string path = $"{currentDirectory}\\{file}";
        switch (extA)
        {
            case ExtensionArchivo.csv:
                CadeteriaToCsv(path);
                break;
            case ExtensionArchivo.json:
                crearJsonCadeteria(path);
                break;
        }
    }
    // Crea un Cliente aleatorio asociado al pedido tambien
    public Pedido BreedDataPedido(int nroPed)
    {
        Random rnd = new Random();
        string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
        string direccion = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
        string telefono = $"3693654{rnd.Next(100, 999)}";
        string pp = $"{rnd.Next(400, 9000)}.{rnd.Next(10, 99)}";
        decimal precio = decimal.Parse(pp);
        // Hacer metodos que retornen direccion y telefono random para no repetir en cada BreedData lo mismo (NO HACER)
        Pedido ped = new Pedido(nroPed, "Ninguna", EstadoPedido.Pendiente, precio, nombre, direccion, telefono, "");
        return ped;
    }

    public void crearJsonCadete(string path)
    {
        Random rnd = new();
        List<Cadete> listaCadetes = new();
        string jsonString;
        for (int i = 0; i < rnd.Next(1, 40); i++)
        {
            string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
            string direccionCad = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
            string telefonoCad = $"3693654{rnd.Next(100, 999)}";
            listaCadetes.Add(new Cadete(i, nombre, direccionCad, telefonoCad));
        }
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(listaCadetes, options);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generando el JSON: {ex.Message}");
            return;
        }

        try
        {
            File.WriteAllText(path, jsonString);
        }
        catch (Exception) { throw; }

    }

    public void crearJsonCadeteria(string path)
    {
        Random rnd = new();
        Cadeteria cadeteria = new();
        string jsonString;
        string nombre = nombresCadeteria[rnd.Next(0, nombresCadeteria.Count)];
        string telefonoCadeteria = $"3693654{rnd.Next(100, 999)}";
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            jsonString = JsonSerializer.Serialize(new Cadeteria(nombre, telefonoCadeteria), options);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error generando el JSON: {ex.Message}");
            return;
        }
        try
        {
            File.WriteAllText(path, jsonString);
        }
        catch (Exception) { throw; }
    }

    private void CadeteriaToCsv(string path)
    {
        Random rnd = new Random();
        var csv = new StringBuilder();
        using (var w = new StreamWriter(path))
        {
            // Una sola cadeteria hace falta :P
            string nombre = nombresCadeteria[rnd.Next(0, nombresCadeteria.Count)];
            string telefonoCadeteria = $"3693654{rnd.Next(100, 999)}";
            string line = string.Format("{0},{1}", nombre, telefonoCadeteria);
            csv.AppendLine(line);
        }
        File.WriteAllText(path, csv.ToString());
    }

    private void CadeteToCsv(string path)
    {
        Random rnd = new Random();

        var csv = new StringBuilder();
        using (var w = new StreamWriter(path))
        {
            for (int i = 0; i < rnd.Next(1, 40); i++)
            {
                string nombre = nombresPersonas[rnd.Next(0, nombresPersonas.Count)];
                string direccionCad = $"{nombresCalle[rnd.Next(0, nombresCalle.Count)]} {rnd.Next(100, 999)}";
                string telefonoCad = $"3693654{rnd.Next(100, 999)}";
                string line = string.Format("{0},{1},{2},{3}", i, nombre, direccionCad, telefonoCad);
                csv.AppendLine(line);
            }
        }
        File.WriteAllText(path, csv.ToString());
    }

}