namespace EspacioCadeteria
{
    public class ResumenCadeteria
    {
        public int CantidadPedidosRealizados { get; set; }
        public decimal PagaACadetes { get; set; }
        public decimal GananciaBruta { get; set; }
        public List<ResumenCadete> ResumenActividadCadetes { get; set; }

    }

    public class ResumenCadete
    {
        public int CantidadPedidosRealizados { get; set; }
        public List<int> PedidosEntregados { get; set; }
    }


}