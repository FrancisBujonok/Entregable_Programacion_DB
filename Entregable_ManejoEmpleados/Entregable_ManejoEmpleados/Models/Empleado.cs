using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_ManejoEmpleados.Models
{
    public class Empleado
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public int IdDepartamento {  get; set; }
        public double Salario {  get; set; }

        public Empleado(string nombre, string email, int departamento, double salario)
        {
            this.Nombre = nombre;
            this.Email = email;
            this.IdDepartamento = departamento;
            this.Salario = salario;
        }
    }
}
