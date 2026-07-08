// Services/PedidoDetalleService.cs
using Microsoft.Data.SqlClient;
using ApiTiendaRopa.Config;
using ApiTiendaRopa.Models;
using System.Collections.Generic;

namespace ApiTiendaRopa.Services
{
    public class PedidoDetalleService
    {
        private readonly ConexionBD _conexion;

        public PedidoDetalleService(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<PedidoDetalle> ObtenerPorPedido(int idPedido)
        {
            var lista = new List<PedidoDetalle>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerDetallesPorPedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_pedido", idPedido);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new PedidoDetalle
                {
                    Id = (int)reader["id"],
                    IdPedido = (int)reader["id_pedido"],
                    IdProducto = (int)reader["id_producto"],
                    Cantidad = (int)reader["cantidad"],
                    PrecioUnitario = (decimal)reader["precio_unitario"]
                });
            }
            return lista;
        }

        public void Crear(PedidoDetalle detalle)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_InsertarDetallePedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id_pedido", detalle.IdPedido);
            cmd.Parameters.AddWithValue("@id_producto", detalle.IdProducto);
            cmd.Parameters.AddWithValue("@cantidad", detalle.Cantidad);
            cmd.Parameters.AddWithValue("@precio_unitario", detalle.PrecioUnitario);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_EliminarDetallePedido", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}