// Services/ProductoService.cs
using Microsoft.Data.SqlClient;
using ApiTiendaRopa.Config;
using ApiTiendaRopa.Models;
using System;
using System.Collections.Generic;

namespace ApiTiendaRopa.Services
{
    public class ProductoService
    {
        private readonly ConexionBD _conexion;

        public ProductoService(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<Producto> ObtenerTodos()
        {
            var lista = new List<Producto>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerProductos", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Producto
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Descripcion = reader["descripcion"].ToString(),
                    Precio = (decimal)reader["precio"],
                    Stock = (int)reader["stock"],
                    ImagenUrl = reader["imagen_url"] as string
                });
            }
            return lista;
        }

        public Producto ObtenerPorId(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerProductoPorId", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Producto
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Descripcion = reader["descripcion"].ToString(),
                    Precio = (decimal)reader["precio"],
                    Stock = (int)reader["stock"],
                    ImagenUrl = reader["imagen_url"] as string
                };
            }
            return null;
        }

        public int Crear(Producto producto)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_InsertarProducto", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", producto.Descripcion);
            cmd.Parameters.AddWithValue("@precio", producto.Precio);
            cmd.Parameters.AddWithValue("@stock", producto.Stock);
            cmd.Parameters.AddWithValue("@imagen_url", (object?)producto.ImagenUrl ?? DBNull.Value);
            conn.Open();
            var resultado = cmd.ExecuteScalar();
            return Convert.ToInt32(resultado);
        }

        public void Actualizar(Producto producto)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ActualizarProducto", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", producto.Id);
            cmd.Parameters.AddWithValue("@nombre", producto.Nombre);
            cmd.Parameters.AddWithValue("@descripcion", producto.Descripcion);
            cmd.Parameters.AddWithValue("@precio", producto.Precio);
            cmd.Parameters.AddWithValue("@stock", producto.Stock);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void ActualizarImagen(int id, string nombreArchivo)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("UPDATE producto SET imagen_url = @imagen_url WHERE id = @id", conn);
            cmd.Parameters.AddWithValue("@imagen_url", nombreArchivo);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_EliminarProducto", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}