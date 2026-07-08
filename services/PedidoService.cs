// Services/PedidoService.cs
using Microsoft.Data.SqlClient;
using ApiTiendaRopa.Config;
using ApiTiendaRopa.Models;
using System.Collections.Generic;

namespace ApiTiendaRopa.Services
{
    public class PedidoService
    {
        private readonly ConexionBD _conexion;

        public PedidoService(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<Pedido> ObtenerTodos()
        {
            var lista = new List<Pedido>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerPedidos", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Pedido
                {
                    Id = (int)reader["id"],
                    IdUsuario = (int)reader["id_usuario"],
                    Estado = reader["estado"].ToString(),
                    Total = (decimal)reader["total"]
                });
            }
            return lista;
        }

        public List<Pedido> ObtenerPorUsuario(int idUsuario)
        {
            var lista = new List<Pedido>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerPedidosPorUsuario", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Pedido
                {
                    Id = (int)reader["id"],
                    IdUsuario = (int)reader["id_usuario"],
                    Estado = reader["estado"].ToString(),
                    Total = (decimal)reader["total"]
                });
            }
            return lista;
        }

        public Pedido ObtenerPorId(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerPedidoPorId", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Pedido
                {
                    Id = (int)reader["id"],
                    IdUsuario = (int)reader["id_usuario"],
                    Estado = reader["estado"].ToString(),
                    Total = (decimal)reader["total"]
                };
            }
            return null;
        }

        public int Crear(Pedido pedido)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_InsertarPedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_usuario", pedido.IdUsuario);
            cmd.Parameters.AddWithValue("@estado", pedido.Estado);
            cmd.Parameters.AddWithValue("@total", pedido.Total);
            conn.Open();
            var resultado = cmd.ExecuteScalar();
            return System.Convert.ToInt32(resultado);
        }

        public void Actualizar(Pedido pedido)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ActualizarPedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", pedido.Id);
            cmd.Parameters.AddWithValue("@id_usuario", pedido.IdUsuario);
            cmd.Parameters.AddWithValue("@estado", pedido.Estado);
            cmd.Parameters.AddWithValue("@total", pedido.Total);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_EliminarPedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}