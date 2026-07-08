// Models/UsuarioLogin.cs
namespace ApiTiendaRopa.Models
{
    public class UsuarioLogin
    {
        public int Id { get; set; }
        public string Nombre { get; set; } =string.Empty;
        public string Correo { get; set; } =string.Empty;
        public int IdRol { get; set; }
    }
}