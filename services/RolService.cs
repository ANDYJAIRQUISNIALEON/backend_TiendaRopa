// Services/RolService.cs
using Microsoft.Data.SqlClient;
using ApiTiendaRopa.Config;
using ApiTiendaRopa.Models;
using System.Collections.Generic;

namespace ApiTiendaRopa.Services
{
    public class RolService
    {
        private readonly ConexionBD _conexion;

        public RolService(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public List<Rol> ObtenerTodos()
        {
            var lista = new List<Rol>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerRoles", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Rol
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString()
                });
            }
            return lista;
        }

        public Rol ObtenerPorId(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerRolPorId", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Rol
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString()
                };
            }
            return null;
        }

        public void Crear(Rol rol)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_InsertarRol", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nombre", rol.Nombre);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}