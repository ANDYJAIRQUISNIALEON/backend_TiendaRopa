// Services/UsuarioService.cs
using Microsoft.Data.SqlClient;
using ApiTiendaRopa.Config;
using ApiTiendaRopa.Models;
using System;
using System.Collections.Generic;

namespace ApiTiendaRopa.Services
{
    public class UsuarioService
    {
        private readonly ConexionBD _conexion;

        public UsuarioService(ConexionBD conexion)
        {
            _conexion = conexion;
        }

        public UsuarioLogin ValidarLogin(string correo, string contrasena)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_LoginUsuario", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@correo", correo);
            cmd.Parameters.AddWithValue("@contrasena", contrasena);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new UsuarioLogin
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Correo = reader["correo"].ToString(),
                    IdRol = (int)reader["id_rol"]
                };
            }
            return null;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerUsuarios", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            conn.Open();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Usuario
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Correo = reader["correo"].ToString(),
                    Contrasena = reader["contrasena"].ToString(),
                    Cedula = reader["cedula"] as string,
                    IdRol = (int)reader["id_rol"]
                });
            }
            return lista;
        }

        public Usuario ObtenerPorId(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ObtenerUsuarioPorId", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Correo = reader["correo"].ToString(),
                    Contrasena = reader["contrasena"].ToString(),
                    Cedula = reader["cedula"] as string,
                    IdRol = (int)reader["id_rol"]
                };
            }
            return null;
        }

        public Usuario BuscarPorCedula(string cedula)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_BuscarUsuarioPorCedula", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@cedula", cedula);
            conn.Open();
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Usuario
                {
                    Id = (int)reader["id"],
                    Nombre = reader["nombre"].ToString(),
                    Correo = reader["correo"].ToString(),
                    Contrasena = reader["contrasena"].ToString(),
                    Cedula = reader["cedula"] as string,
                    IdRol = (int)reader["id_rol"]
                };
            }
            return null;
        }

        public void Crear(Usuario usuario)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_InsertarUsuario", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@correo", usuario.Correo);
            cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasena);
            cmd.Parameters.AddWithValue("@cedula", (object?)usuario.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id_rol", usuario.IdRol);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Actualizar(Usuario usuario)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_ActualizarUsuario", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", usuario.Id);
            cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
            cmd.Parameters.AddWithValue("@correo", usuario.Correo);
            cmd.Parameters.AddWithValue("@contrasena", usuario.Contrasena);
            cmd.Parameters.AddWithValue("@cedula", (object?)usuario.Cedula ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@id_rol", usuario.IdRol);
            conn.Open();
            cmd.ExecuteNonQuery();
        }

        public void Eliminar(int id)
        {
            using var conn = _conexion.GetConnection();
            using var cmd = new SqlCommand("sp_EliminarUsuario", conn);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            cmd.ExecuteNonQuery();
        }
    }
}