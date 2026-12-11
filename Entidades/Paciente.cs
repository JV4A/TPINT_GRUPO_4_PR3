using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public class Paciente
    {
        private int idPaciente;
        private string dni;
        private string nombre;
        private string apellido;
        private string sexo;
        private string nacionalidad;
        private DateTime fechaNacimiento;
        private string direccion;
        private int idLocalidad;
        private string email;
        private string telefono;
        private bool estado;



        public Paciente()
        {
        }
        public int IdPaciente
        {
            get { return idPaciente; }
            set { idPaciente = value; }
        }

        public string Dni
        {
            get { return dni; }
            set {  dni = value; }
        }
        public string Nombre
        {
            get { return nombre; }
            set {  nombre = value; }
        }
        public string Apellido
        {
            get { return apellido; }
            set {  apellido = value; }
        }
        public string Sexo
        {
            get { return sexo; }
            set { sexo = value; }
        }
        public string Nacionalidad
        {
            get { return nacionalidad; }
            set { nacionalidad = value; }
        }
        public DateTime FechaNacimiento
        {
            get { return fechaNacimiento; }
            set {  fechaNacimiento = value;}
        }
        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }
        public int IdLocalidad
        {
            get { return idLocalidad; }
            set { idLocalidad = value; }
        }
        public string Email
        {
            get { return email; }
            set { email = value; }
        }
        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }
        public bool Estado
        {
            get { return estado; }
            set {  estado = value; }
        }
    }
}
