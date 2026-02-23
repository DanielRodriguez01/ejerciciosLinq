using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ejerciciosLinq
{
    public class Program
    {
        static void Main(string[] args)
        {

            List <Usuario> usuarios = new List <Usuario>
            {
                new Usuario{Nombre = "Daniel", Apellido = "Rodriguez", Edad = 28, Cargo = "Desarrollo Web", Sueldo = 350000 , DNI = "40402079"},
                new Usuario{Nombre = "Yamila", Apellido = "Ayala", Edad = 23 , Cargo = "Diseño UI", Sueldo = 300000 , DNI = "42098434"},
                new Usuario{Nombre = "Lucia", Apellido = "Castro", Edad = 24, Cargo = "Base de Datos", Sueldo = 250000 , DNI = "41234668"},
                new Usuario{Nombre = "Carlos", Apellido = "Perez", Edad = 33, Cargo = "Desarrollo Web", Sueldo = 310000 , DNI = "37000234"},
                new Usuario{Nombre = "Juan", Apellido = "Gomez", Edad = 34, Cargo = "Diseño UI", Sueldo = 300000 , DNI = "36636213"},
                new Usuario{Nombre = "Sebastian", Apellido = "Lopez", Edad = 20, Cargo = "Base de Datos", Sueldo = 250000 , DNI = "44912231"},
                new Usuario{Nombre = "Manuel", Apellido = "Diaz", Edad = 22 , Cargo = "Desarrollo Web", Sueldo = 320000 , DNI = "459456879"},
                new Usuario{Nombre = "Pablo", Apellido = "Esquivel", Edad = 40, Cargo = "Diseño UI", Sueldo = 300000 , DNI = "30333099"},
                new Usuario{Nombre = "Sofie", Apellido = "Fernandez", Edad = 44, Cargo = "Base de Datos", Sueldo = 250000 , DNI = "268989111"},
                new Usuario{Nombre = "Kayla", Apellido = "Gallardo", Edad = 55, Cargo = "Desarrollo Web", Sueldo = 330000 , DNI = "209894563"},
                new Usuario{Nombre = "Katty", Apellido = "Price", Edad = 30, Cargo = "Diseño UI", Sueldo = 300000 , DNI = "41934656"},
                new Usuario{Nombre = "Valeria", Apellido = "Quinteros", Edad = 45, Cargo = "Base de Datos", Sueldo = 250000 , DNI = "299345647"},
                new Usuario{Nombre = "Victor", Apellido = "Heredia", Edad = 65, Cargo = "Jefe", Sueldo = 500000 , DNI = "20000000"}

            };

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("1) ¿Quienes cobran mas de 360000?");
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("");
            Console.WriteLine("Los trabajadores que cobran mas de 360000 pesos son: ");
            Console.WriteLine("");

            var sueldoMayor3600 = usuarios.Where(u => u.Sueldo > 360000).ToList();
            foreach(var s in sueldoMayor3600)
            {
                Console.WriteLine($"{s.Nombre} {s.Apellido} su sueldo es: {s.Sueldo} pesos");
            }

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("2) ¿Quienes trabajan en el sector de Diseño UI");
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("");
            Console.WriteLine("La cantidad de trabajadores que estan en el sector de Diseñoson : ");
            Console.WriteLine("");

            var trabajadoresUI = usuarios.Count(u => u.Cargo == "Diseño UI");

            Console.WriteLine($"Cantidad : {trabajadoresUI}");


            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("3) ¿Que trabajador es el mas joven?");
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("");
            Console.WriteLine("El trabajador mas joven es : ");
            Console.WriteLine("");

            var trabajadorJoven = usuarios.MinBy(u => u.Edad);
            Console.WriteLine($"El trabajador mas joven es: {trabajadorJoven.Nombre}  {trabajadorJoven.Apellido}, ya que su edad es de {trabajadorJoven.Edad} años");

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("4) ¿Trabajadores ordenados por apellidos?");
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("");
            Console.WriteLine("Lista : ");
            Console.WriteLine("");


            var ordenPorApellido = usuarios.OrderBy(u => u.Apellido).ToList();

            foreach(var ap in ordenPorApellido)
            {
                Console.WriteLine($"{ap.Apellido} - {ap.Nombre}");
            }



            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("5) ¿Cuales son los DNI's de los trabajadores?");
            Console.WriteLine("-----------------------------------");

            Console.WriteLine("");
            Console.WriteLine("Lista de DNI's : ");
            Console.WriteLine("");

            var dniTrabajadores = usuarios.Select(u => u.DNI).
                                  OrderByDescending(u => u).ToList();

            foreach(var d in dniTrabajadores)
            {
                Console.WriteLine(d);
            }

            Console.WriteLine("");
            Console.WriteLine("Etapa 2---------------------------");

            Console.WriteLine("1) ¿Cuales es el Desarrollador Web mejor pago?");

            Console.WriteLine("");
            Console.WriteLine("El mejor pagado es : ");
            Console.WriteLine("");

            var desarrolloMejorPago = usuarios.Where(u => u.Cargo == "Desarrollo Web").
                                      OrderByDescending(u => u.Sueldo).
                                      FirstOrDefault();

            Console.WriteLine($"{desarrolloMejorPago.Nombre} {desarrolloMejorPago.Apellido} - su sueldo es: {desarrolloMejorPago.Sueldo}");


            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("2) ¿Cuales es el sueldo promedio de los Desarrolladores Web?");

            Console.WriteLine("");
            Console.WriteLine("El sueldo promedio en la actualidad es : ");
            Console.WriteLine("");

            var sueldoPromedioDWeb = usuarios.Where(u => u.Cargo == "Desarrollo Web").
                                    Average(u => u.Sueldo);

            Console.WriteLine($"El sueldo promedio es : {sueldoPromedioDWeb} pesos");

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("3) Empleados mayores de 25 años, ordenados por edad descendente mostrando Nombre y Edad");

            Console.WriteLine("");
            Console.WriteLine("Lista con Nombre y Apellido: ");
            Console.WriteLine("");

            var datosEmpleados = usuarios.Where(u => u.Edad > 25).
                                 OrderByDescending(u => u.Edad).
                                 Select(u => new
                                 {
                                     u.Nombre,
                                     u.Edad

                                 }).ToList();

            foreach(var emp in datosEmpleados)
            {
                Console.WriteLine($"{emp.Nombre} - {emp.Edad}");
            }


            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("4) Total de sueldos por cargos");

            Console.WriteLine("");
            Console.WriteLine("Total de sueldos: ");
            Console.WriteLine("");


            var totalSueldosPorCargos = usuarios.GroupBy(u => u.Cargo).
                                        Select(grupo => new
                                        {
                                            Cargo = grupo.Key,
                                            Total = grupo.Sum(u => u.Sueldo)
                                        }).ToList();


            foreach( var sueldoTotal in totalSueldosPorCargos)
            {
                Console.WriteLine($" El sueldo total de los empleados del cargo {sueldoTotal.Cargo} es de {sueldoTotal.Total}");
            }

            Console.WriteLine("");
            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("Parte 3 - Mini Sistema --------------");
            Console.WriteLine("");

            Console.WriteLine("1) Total de empleados");
            Console.WriteLine("2) Empleado mejor pago");
            Console.WriteLine("3) Empleado con menos pago");
            Console.WriteLine("4) Promedio de sueldos");
            Console.WriteLine("5) Lista ordenada de sueldos");
            Console.WriteLine("6) Cantidad de empleados por cargo");


            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine($"1)El total de empleados son: {usuarios.Count()} empleados... ");

            Console.WriteLine("");
            Console.WriteLine("");

            var empleadoMejorPago = usuarios.MaxBy(u => u.Sueldo);

            Console.WriteLine($"2) El empleado mejor pagado es: {empleadoMejorPago.Apellido} {empleadoMejorPago.Nombre} con un salario de: {empleadoMejorPago.Sueldo} pesos");

            Console.WriteLine("");
            Console.WriteLine("");

            var empleadoPeorPagado = usuarios.MinBy(u => u.Sueldo);
            Console.WriteLine($"3) El empleado que gana menos es: {empleadoPeorPagado.Apellido} {empleadoPeorPagado.Nombre} con un salario de: {empleadoPeorPagado.Sueldo}");

            Console.WriteLine("");
            Console.WriteLine("");

            var promedioDeLosSueldos = usuarios.Average(u => u.Sueldo);
            Console.WriteLine($" 4) El sueldo promedio entre todos los trabajadores es: {promedioDeLosSueldos} pesos");


            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("5) Lista ordenada de sueldos: ");
            Console.WriteLine("");
            Console.WriteLine("");

            var sueldosOrdenadosAsc = usuarios.OrderBy(u => u.Sueldo).ToList();

            foreach(var sp in sueldosOrdenadosAsc)
            {
                Console.WriteLine($"{sp.Nombre} {sp.Apellido} sueldo :  {sp.Sueldo}");
            }

            Console.WriteLine("");
            Console.WriteLine("");

            Console.WriteLine("6) Cantidad de trabajadores por cargo: ");
            Console.WriteLine("");
            Console.WriteLine("");

            var cantidadPorCargo = usuarios.GroupBy(u => u.Cargo).
                                   Select(cant => new
                                   {
                                       Cargo = cant.Key,
                                       Cantidad = cant.Count()

                                   }).ToList();

            Console.WriteLine("");

            foreach( var cantidad in cantidadPorCargo)
            {
                Console.WriteLine($"{cantidad.Cargo} - {cantidad.Cantidad}");
            }

        }
    }
}
