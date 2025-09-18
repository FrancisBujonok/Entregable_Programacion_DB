
using Entregable_ManejoEmpleados.Data_1;
using Entregable_ManejoEmpleados.Models;
using Entregable_ManejoEmpleados.Repository;

bool salir = false;


while (salir == false)
{
    MostrarMenu();
    int opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
            Console.WriteLine("Ingrese el nombre: ");
            string nombre = Console.ReadLine();
            Console.WriteLine("Ingrese el Email: ");
            string email = Console.ReadLine();
            var registrado = EmpleadoRepository.EmailRegistrado(email);

            if (registrado == null)
            {
                Console.WriteLine("Ingrese el Nombre del departamento: ");
                string nombredepartamento = Console.ReadLine();
                var Departamento = DepartamentoRepository.BuscarDepartamento(nombredepartamento);
                if(Departamento == null)
                {
                    Console.WriteLine("No existe ese departamento.");
                }
                else
                {
                    Console.WriteLine("Ingrese el salario: ");
                    double salario = double.Parse(Console.ReadLine());
                    Empleado nuevoEmpleado = new Empleado(nombre, email, Departamento.ID, salario);
                }
            }
            else
            {
                Console.WriteLine("El email ya se encuentra registrado.");
            }
            break;

        case 2:
            EmpleadoRepository.ActualizarSalario();
            break;
        case 3:
            EmpleadoRepository.EliminarEmpleado();
            break;
        case 5:
            EmpleadoRepository.MostrarEstadisticas();
            break;

    }
}
void MostrarMenu()
{
    Console.WriteLine("**-Menu de Consola-**");
    Console.WriteLine("Seleccione Una Opción: ");
    Console.WriteLine("1 - Registrar nuevo empleado");
    Console.WriteLine("2 - Actualizar salario de empleado");
    Console.WriteLine("3 - Eliminar empleado");
    Console.WriteLine("4 - Registrar nuevo departamento");
    Console.WriteLine("5 - Estadísticas de empleados");
    Console.WriteLine("6 - Salir");
}