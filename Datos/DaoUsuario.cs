using System;
using System.Data;
using System.Data.SqlClient;
using Entidades;

namespace Datos
{
    public class DaoUsuario
    {
        private AccesoDatos datos = new AccesoDatos();

        // Busca un usuario activo con ese nombre y contraseña (Pauta 2).
        // Usa la vista vw_UsuariosLogin, trayendo el nombre
        // NULL si no existe
        public Usuario ObtenerUsuarioLogin(string nombreUsuario, string contrasenia)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdUsuario, NombreUsuario, Tipo, Legajo, NombreMostrar " +
                "FROM vw_UsuariosLogin " +
                "WHERE NombreUsuario = @NombreUsuario AND Contrasenia = @Contrasenia AND Estado = 1");
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
            comando.Parameters.AddWithValue("@Contrasenia", contrasenia);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            Usuario usuario = new Usuario();
            usuario.IdUsuario = Convert.ToInt32(fila["IdUsuario"]);
            usuario.NombreUsuario = fila["NombreUsuario"].ToString();
            usuario.Tipo = fila["Tipo"].ToString();
            if (fila["Legajo"] != DBNull.Value)
            {
                usuario.Legajo = Convert.ToInt32(fila["Legajo"]);
            }
            usuario.NombreMostrar = fila["NombreMostrar"].ToString();
            return usuario;
        }

        //verifica que no existe el nombre de usuario ingresado
        public bool ExisteNombreUsuario (string nombreUsuario)
        {
            SqlCommand comando = new SqlCommand("SELECT IdUsuario FROM Usuarios WHERE NombreUsuario = @NombreUsuario");
            comando.Parameters.AddWithValue ("@NombreUsuario", nombreUsuario);
            return datos.Existe(comando);
        }

        //Se hace el INSERT del usuario del tipo MEDICO a la base de datos
        public int InsertarUsuarioMedico(Usuario usuario)
        {
            SqlCommand comando = new SqlCommand("INSERT INTO Usuarios (NombreUsuario, Contrasenia, Tipo, Legajo, NombreMostrar, Estado) " +
                "VALUES (@NombreUsuario, @Contrasenia, 'M', @Legajo, NULL, 1)");
            comando.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
            comando.Parameters.AddWithValue("@Contrasenia", usuario.Contrasenia);
            comando.Parameters.AddWithValue("@Legajo", usuario.Legajo);

            return datos.EjecutarComando(comando);
        }

        public Usuario ObtenerUsuarioPorLegajo(int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdUsuario, NombreUsuario, Contrasenia, Tipo, Legajo, NombreMostrar " +
                "FROM Usuarios WHERE Legajo = @Legajo AND Estado = 1");
            comando.Parameters.AddWithValue("@Legajo", legajo);

            DataTable tabla = datos.ObtenerTabla(comando);
            if (tabla.Rows.Count == 0)
            {
                return null;
            }

            DataRow fila = tabla.Rows[0];
            Usuario usuario = new Usuario();
            usuario.IdUsuario = Convert.ToInt32(fila["IdUsuario"]);
            usuario.NombreUsuario = fila["NombreUsuario"].ToString();
            usuario.Contrasenia = fila["Contrasenia"].ToString();
            usuario.Tipo = fila["Tipo"].ToString();
            if (fila["Legajo"] != DBNull.Value)
            {
                usuario.Legajo = Convert.ToInt32(fila["Legajo"]);
            }
            if (fila["NombreMostrar"] != DBNull.Value)
            {
                usuario.NombreMostrar = fila["NombreMostrar"].ToString();
            }

            return usuario;
        }

        public bool ExisteNombreUsuarioEnOtro(string nombreUsuario, int legajo)
        {
            SqlCommand comando = new SqlCommand(
                "SELECT IdUsuario FROM Usuarios WHERE NombreUsuario = @NombreUsuario AND (Legajo IS NULL OR Legajo != @Legajo)");
            comando.Parameters.AddWithValue("@NombreUsuario", nombreUsuario);
            comando.Parameters.AddWithValue("@Legajo", legajo);
            return datos.Existe(comando);
        }
        public int ModificarUsuarioMedico(Usuario usuario)
        {
            SqlCommand comando = new SqlCommand(
                "UPDATE Usuarios SET NombreUsuario = @NombreUsuario, Contrasenia = @Contrasenia " +
                "WHERE Legajo = @Legajo");
            comando.Parameters.AddWithValue("@NombreUsuario", usuario.NombreUsuario);
            comando.Parameters.AddWithValue("@Contrasenia", usuario.Contrasenia);
            comando.Parameters.AddWithValue("@Legajo", usuario.Legajo);

            return datos.EjecutarComando(comando);
        }

    }
}