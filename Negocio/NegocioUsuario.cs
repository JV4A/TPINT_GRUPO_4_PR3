using Datos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio
{
    public class NegocioUsuario
    {
        private DaoUsuario daoUsuario = new DaoUsuario();

        public Usuario ObtenerUsuarioLogin(string nombreUsuario, string contrasenia)
        {
            return daoUsuario.ObtenerUsuarioLogin(nombreUsuario, contrasenia);
        }
        public bool ExisteNombreUsuario (string nombreUsuario)
        {
            return daoUsuario.ExisteNombreUsuario(nombreUsuario);
        }
        public bool AgregarUsuarioMedico(Usuario usuario)
        {
            if (daoUsuario.ExisteNombreUsuario(usuario.NombreUsuario))
            {
                return false;
            }
            int filasAfectadas = daoUsuario.InsertarUsuarioMedico(usuario);
            if (filasAfectadas > 0)
            {
                return true;
            }
            return false;
        }

        public Usuario ObtenerUsuarioPorLegajo(int legajo)
        {
            return daoUsuario.ObtenerUsuarioPorLegajo(legajo);
        }

        public bool ExisteNombreUsuarioEnOtro(string nombreUsuario, int legajo)
        {
            return daoUsuario.ExisteNombreUsuarioEnOtro(nombreUsuario, legajo);
        }

        public bool ModificarUsuarioMedico(Usuario usuario)
        {
            if (daoUsuario.ExisteNombreUsuarioEnOtro(usuario.NombreUsuario, usuario.Legajo))
            {
                return false;
            }

            return daoUsuario.ModificarUsuarioMedico(usuario) > 0;
        }
    }
}
