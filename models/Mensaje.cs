using System;

namespace ApiTiendaRopa.Models
{
    public class Mensaje
    {
        public int Id { get; set; }
        public int IdPedido { get; set; }
        public int IdUsuario { get; set; }
        public string Detalle { get; set; }=  string.Empty;
        public DateTime Fecha { get; set; }
    }
}
