using System.Collections.ObjectModel;
using System.Globalization;
using EspacioAccesoDatos;
using EspacioCadete;
using EspacioPedido;
namespace EspacioCadeteria
{
    public class Cadeteria
    {
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public List<Cadete> ListadoCadetes { get; set; }
        public List<Pedido> ListadoPedidos { get; set; }

        public Cadeteria()
        {
            this.ListadoCadetes = new();
            this.ListadoPedidos = new();
        }
        public Cadeteria(string nombre, string telefono)
        {
            this.Nombre = nombre;
            this.Telefono = telefono;
            this.ListadoCadetes = new List<Cadete>();
            this.ListadoPedidos = new();
        }

        public decimal JornalACobrar(int idCadete)
        {
            int pedidosEntregados = this.ListadoPedidos.FindAll(p => p.CadeteEncargado.Id.Equals(idCadete) && p.Estado.Equals(EstadoPedido.Entregado)).Count;
            return 500 * pedidosEntregados;
        }

        public void AgregarCadete(int id, string nombre, string direccion, string telefono)
        {
            Cadete cadete = new Cadete(id, nombre, direccion, telefono);
            this.ListadoCadetes.Add(cadete);
        }

        public void Cargar(ExtensionArchivo selectedExten)
        {
            string currentDirectory = Directory.GetCurrentDirectory();
            if (currentDirectory.Contains("bin" + Path.DirectorySeparatorChar))
            {
                currentDirectory = Directory.GetParent(currentDirectory).Parent.Parent.FullName;
            }
            string fileNameCadetes = "datosCadetes.";
            string fileNameCadeteria = "datosCadeteria.";
            fileNameCadetes += selectedExten.ToString();
            fileNameCadeteria += selectedExten.ToString();
            string fullPathCadetes = currentDirectory + "\\" + fileNameCadetes;
            string fullPathCadeteria = currentDirectory + "\\" + fileNameCadeteria;
            Cadeteria cad;
            bool exFPCS = File.Exists(fullPathCadetes);
            bool exFPC = File.Exists(fullPathCadeteria);
            if (!File.Exists(fullPathCadetes) && !File.Exists(fullPathCadeteria))
            {
                DataBreeder dataBreeder = new DataBreeder();
                if (!File.Exists(fullPathCadetes))
                {
                    dataBreeder.BreedDataCadete(selectedExten);
                }
                if (!File.Exists(fullPathCadeteria))
                {
                    dataBreeder.BreedDataCadeteria(selectedExten);
                }
            }

            switch (selectedExten)
            {
                case ExtensionArchivo.json:
                    AccesoADatosJSON dataJSON = new();
                    this.ListadoCadetes = dataJSON.CargarCadeteDeArchivo(fullPathCadetes);
                    cad = dataJSON.CargarCadeteriaDeArchivo(fullPathCadeteria);
                    this.Nombre = cad.Nombre;
                    this.Telefono = cad.Telefono;
                    break;
                case ExtensionArchivo.csv:
                    AccesoADatosCSV dataCSV = new();
                    this.ListadoCadetes = dataCSV.CargarCadeteDeArchivo(fullPathCadetes);
                    cad = dataCSV.CargarCadeteriaDeArchivo(fullPathCadeteria);
                    this.Nombre = cad.Nombre;
                    this.Telefono = cad.Telefono;
                    break;

            }

            // DataBreeder unico de la implementacion planteada para la prueba de los datos 

        }

        public void Informe()
        {
            IEnumerable<Pedido> pedidosEntregados =
                from pedido in this.ListadoPedidos
                where pedido.Estado == EstadoPedido.Entregado
                select pedido;
            decimal totalRealizados = pedidosEntregados.Count();
            decimal pagaACadetes = 0;
            ListadoCadetes.ForEach(c => pagaACadetes += JornalACobrar(c.Id));
            decimal gananciaBruta = pedidosEntregados
                                    .Sum(p => p.MontoAPagar);
            ResumenCadeteria resumenCadeteria = new();
            List<ResumenCadete> resumenCadete = new();
         
            this.ListadoCadetes.ForEach(c =>
            {
                var pedidosEntregadosCadete = pedidosEntregados.Where(p => p.CadeteEncargado.Id == c.Id);
                decimal cantidadPedidosEntregados = pedidosEntregadosCadete.Count();
                decimal distribucionProcentual = (cantidadPedidosEntregados / totalRealizados) * 100;
            });

        }

        public List<Tuple<int, int>> MostrarAsignacionPedidos()
        {
            List<Tuple<int, int>> listaAsignaciones = new();
            this.ListadoPedidos.ForEach(p => listaAsignaciones.Add(new Tuple<int, int>(p.Nro, p.CadeteEncargado.Id)));
            return listaAsignaciones;
        }

        public void AsignarCadeteAPedidos(int idPed, int idCad)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(idPed));
            ped.CambiarEstadoPedido(EstadoPedido.Activo);
            Cadete cad = this.ListadoCadetes.Find(c => c.Id.Equals(idCad));
            ped.CadeteEncargado = cad;
        }

        public void EntregarPedido(int nroPedido)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(nroPedido));
            if (!ped.Equals(null))
            {
                ped.GestionEntregas();
            }
        }

        public void ReasignarPedido(int nroPed, int idOrigen, int idDestino)
        {
            Pedido ped = this.ListadoPedidos.Find(p => p.Nro.Equals(nroPed));
            Cadete cad = this.ListadoCadetes.Find(c => c.Id.Equals(idDestino));
            if (!ped.Equals(null) && ped.CadeteEncargado.Id.Equals(idOrigen) && !cad.Equals(null))
            {
                ped.CadeteEncargado = cad;
            }
        }

        // Alta de pedido aleatoria
        public Pedido AltaPedidos(int nro)
        {
            DataBreeder dbr = new DataBreeder();
            Pedido pedido = dbr.BreedDataPedido(nro);
            string montoAPagarFormatted = pedido.MontoAPagar.ToString("C", new CultureInfo("es-Ar"));
            return pedido;
        }

    }
}