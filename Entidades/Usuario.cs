using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    // Usuario del sistema: Administrador (Tipo 'A') o Médico (Tipo 'M')
    public class Usuario
    {
        private int idUsuario;
        private string nombreUsuario;
        private string tipo;
        private int legajo;           
        private string nombreMostrar; // nombre que se ve en las pantallas
        private string contrasenia;

        public Usuario()
        {
        }

        public int IdUsuario
        {
            get { return idUsuario; }
            set { idUsuario = value; }
        }

        public string NombreUsuario
        {
            get { return nombreUsuario; }
            set { nombreUsuario = value; }
        }

        public string Tipo
        {
            get { return tipo; }
            set { tipo = value; }
        }

        public int Legajo
        {
            get { return legajo; }
            set { legajo = value; }
        }

        public string NombreMostrar
        {
            get { return nombreMostrar; }
            set { nombreMostrar = value; }
        }
        public string Contrasenia
        {
            get { return contrasenia; }
            set { contrasenia = value; }
        }

        public bool EsAdministrador()
        {
            return tipo == "A";
        }
    }
}