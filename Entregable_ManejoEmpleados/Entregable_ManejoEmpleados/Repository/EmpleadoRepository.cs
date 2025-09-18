using Entregable_ManejoEmpleados.Data_1;
using Entregable_ManejoEmpleados.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entregable_ManejoEmpleados.Repository
{
    public static class EmpleadoRepository
    {
        public static Empleado? EmailRegistrado(string email)
        {
            using var context = new ApplicationDbContext();

            return context.empleados.FirstOrDefault(e => e.Email == email);
        }
        public static void GuardarEmpleado(Empleado empleado)
        {
            using var context = new ApplicationDbContext();
            context.empleados.Add(empleado);
            context.SaveChanges();
        }
        public static void EliminarEmpleado()
        {
            using (var context = new ApplicationDbContext())
            {
                Console.Write("Email del empleado: ");
                string email = Console.ReadLine();

                var empleado = context.empleados.FirstOrDefault(e => e.Email == email);

                if (empleado == null)
                {
                    Console.WriteLine("Empleado no encontrado.");
                    return;
                }

                context.empleados.Remove(empleado);
                context.SaveChanges();

                Console.WriteLine("Empleado eliminado.");
            }
        }
        public static void MostrarEstadisticas()
        {
            using var context = new ApplicationDbContext();
            var empleados = context.empleados.ToList();

            Console.WriteLine($"Total empleados: {empleados.Count}");
            Console.WriteLine($"Promedio salario: {empleados.Average(e => e.Salario)}");
            Console.WriteLine($"Salario máximo: {empleados.Max(e => e.Salario)}");
            Console.WriteLine($"Salario mínimo: {empleados.Min(e => e.Salario)}");

            var agrupados = empleados.GroupBy(e => e.IdDepartamento);
            foreach (var grupo in agrupados)
            {
                Console.WriteLine($"Departamento {grupo.Key} tiene {grupo.Count()} empleados");
            }
        }
        public static void ActualizarSalario()
        {
            using (var context = new ApplicationDbContext())
            {
                Console.Write("Ingrese el email del empleado: ");
                string email = Console.ReadLine();

                var empleado = context.empleados.FirstOrDefault(e => e.Email == email);

                if (empleado == null)
                {
                    Console.WriteLine("No se encontró un empleado con ese email.");
                    return;
                }

                Console.Write("Ingrese el nuevo salario: ");
                decimal nuevoSalario = decimal.Parse(Console.ReadLine());

                empleado.Salario = (double)nuevoSalario;
                context.SaveChanges();

                Console.WriteLine("Salario actualizado correctamente.");
            }
        }

    }
}
