using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PracticaJudicial
{
    public class Ejercicios
    {
        public void TraerTodosLosEmpleados()
        {
            using(var context = new AppDbContext())
            {
                Console.WriteLine("Trayendo todos los empleados...");
                var Empleados = context.Empleados;
                foreach(var e in Empleados)
                {
                    Console.WriteLine($"{e.Nombre} | {e.Edad} | {e.Salario} | Id:{e.Id} |deptID: {e.DeptId} ");
                }
            }
        }
        // EJERCICIO 1: Listado Simple
        public void ResolverEjercicio1()
        {
            Console.WriteLine("\n--- EJERCICIO 1: Listado Simple ---");

            using (var context = new AppDbContext())
            {
                var lista = context.Empleados.ToList();

                foreach (var e in lista)
                {
                    Console.WriteLine($"Nombre: {e.Nombre} - Sueldo: ${e.Salario}");
                }
            }
        }

        // 2. FILTRADO EXACTO
        // Obtener y mostrar solo los empleados que pertenezcan al departamento "Desarrollo de Sistemas".
        // Pista: Necesitarás saber el ID de ese depto o usar .Include() para filtrar por nombre.
        // Tu código aquí:
        // EJERCICIO 2: Filtrado
        public void ResolverEjercicio2()
        {
            Console.WriteLine("\n--- EJERCICIO 2: Solo Sistemas ---");

            using (var context = new AppDbContext())
            {
                var departamentoSistemasID = context.Departamentos.Where(d => d.Nombre == "Desarrollo de Sistemas")
                    .Select(d => d.Id)
                    .FirstOrDefault();
                var empleadosSistemas = context.Empleados.Where(e => e.DeptId == departamentoSistemasID).ToList();
                Console.WriteLine($"Empleados del departamento de Desarrollo de Sistemas: \n");
                foreach (var e in empleadosSistemas)
                {
                    Console.WriteLine($"Nombre: {e.Nombre}");
                }
            }
        }
      

        // 3. ORDENAMIENTO
        // Listar todos los empleados ordenados por salario de mayor a menor.
        // Tu código aquí:
        public void ResolverEjercicio3()
        {
            Console.WriteLine("\n--- EJERCICIO 3: Empleados ordenados por salario ---");
            using(var context = new AppDbContext())
            {
                var empleadosOrdenados = context.Empleados.OrderByDescending(e => e.Salario).ToList();
                foreach (var e in empleadosOrdenados)
                {
                    Console.WriteLine($"Nombre: {e.Nombre} - Salario: ${e.Salario}");
                }
            }

        }

        // 4. BÚSQUEDA POR TEXTO PARCIAL
        // Buscar empleados cuyo nombre contenga la letra "a" (mayúscula o minúscula).
        // Tu código aquí:
        public void ResolverEjercicio4()
        {
            Console.WriteLine("\n--- EJERCICIO 4: Empleados con 'a' en el nombre ---");
            using (var context = new AppDbContext())
            {
                var empleadosConA = context.Empleados.Where(e => e.Nombre.Contains("a")).ToList();
                foreach (var e in empleadosConA)
                {
                    Console.WriteLine($"Nombre: {e.Nombre}\n Id: {e.Id}");
                }
            }
        }

        // =============================================================
        // NIVEL 2: MODIFICACIÓN DE DATOS (CREATE, UPDATE, DELETE)
        // =============================================================

        // 5. CREACIÓN (INSERT)
        // Agregar un nuevo empleado llamado "Fabián" al departamento de "Recursos Humanos" con un salario de 2500.
        // IMPORTANTE: No olvides guardar los cambios.
        // Tu código aquí:
        public void ResolverEjercicio5()
        {
            using(var context = new AppDbContext())
            {
                Empleado empleadoNuevo = new Empleado { Nombre = "Seba", Edad = 25, Salario = 2506, DeptId = 1 };
                context.Add(empleadoNuevo);
                context.SaveChanges();
                Console.WriteLine("Empleado añadido. \n Cambios guardados.");
            }
        }

        // 6. ACTUALIZACIÓN (UPDATE)
        // Buscar al empleado "Carlos" (o uno que sepas que existe).
        // Aumentarle el salario en un 10%.
        // Guardar el cambio.
        // Tu código aquí:

        public void ResolverEjercicio6()
        {
            using(var context = new AppDbContext())
            {
                var empleadoPActualizar = context.Empleados.FirstOrDefault(e => e.Nombre == "Carlos");
                if (empleadoPActualizar != null)
                {
                    empleadoPActualizar.Salario = empleadoPActualizar.Salario * 1.1m;
                    context.SaveChanges();
                    Console.WriteLine("Se actualizó un 10% más el salario y se guardaron los cambios.");
                }
            }
        }
        // 7. ELIMINACIÓN (DELETE)
        // Buscar al empleado con el ID más bajo de toda la base de datos y eliminarlo.
        // Tu código aquí:
        public void ResolverEjercicio7()
        {
            using (var context = new AppDbContext())
            { 
                var empleadoMasBajo = context.Empleados.FirstOrDefault();
                foreach(var e in context.Empleados)
                {
                    if(empleadoMasBajo != null && e.Id < empleadoMasBajo.Id)
                    {
                        empleadoMasBajo = e;
                    }
                }
                context.Empleados.Remove(empleadoMasBajo);
                context.SaveChanges();
                Console.WriteLine("Cambios guardados.");
            }
        }



        // =============================================================
        // NIVEL 3: CONSULTAS AVANZADAS Y REPORTES (LO QUE PIDEN EN EL EXAMEN)
        // =============================================================

        // 8. PROYECCIÓN (SELECT)
        // No traigas el objeto Empleado entero. Crea una consulta que devuelva una lista de Strings 
        // con el formato: "EMPLEADO: [Nombre] - GANA: $[Salario]".
        // Imprime esa lista.
        // Tu código aquí:

        public void ResolverEjercicio8()
        {
            Console.WriteLine("Proyectando empleados...");
            using (var context = new AppDbContext())
            {
                var empleados = context.Empleados.Select(e => ("EMPLEADO: "  + e.Nombre + "- GANA: $" + e.Salario)).ToList();
                if(empleados != null)
                {
                    foreach(var e in empleados)
                    {
                        Console.WriteLine(e);
                    }
                }
            }
        }


        // 9. FUNCIONES DE AGREGACIÓN (COUNT, MAX, MIN)
        // Calcular y mostrar en consola:
        // - Cuántos empleados hay en total.
        // - Cuál es el salario más alto de la empresa.
        // - Cuál es el promedio de edad de los empleados.
        // Tu código aquí:
        public void ResolverEjercicio9()
        {
            using(var context = new AppDbContext())
            {
                var empleados = context.Empleados;
                decimal sumaEdades = 0;
                int cantEmpleados = 0;
                decimal salMax = 0;
                
                foreach(var e in empleados)
                {
                    cantEmpleados++;
                    sumaEdades += e.Edad;
                    if(e.Salario > salMax)
                    {
                        salMax = e.Salario;
                    }
                }
                Console.WriteLine($"Cantidad de empleados: { cantEmpleados}. " );
                Console.WriteLine($"Salario más alto: ${ salMax}. " );
                Console.WriteLine($"Promedio de edad de los empleados: {sumaEdades/cantEmpleados} años.");
            }
        }

        // 10. GROUP BY (NIVEL "SR")
        // Agrupar los empleados por Departamento.
        // Mostrar el nombre del departamento y la suma total de salarios que se pagan en ese departamento.
        // Pista: .Include() -> .GroupBy() -> .Select(x => new { ... })
        // Tu código aquí:
        
        public void ResolverEjercicio10()
        {
            using(var context = new AppDbContext())
            {
                var departamentos = context.Empleados.GroupBy(e => e.DeptId);
                var nombres = context.Departamentos.Select(d => d.Nombre).ToList();
                
                foreach(var dept in departamentos)
                {
                    decimal sumaTot = 0;
                    Console.WriteLine($"Departamento: {dept.Key.ToString()} {nombres[dept.Key-1] } ");
                    foreach(var e in dept)
                    {
                        Console.WriteLine($"{e.Nombre}");
                        sumaTot += e.Salario;
                    }
                    Console.WriteLine($"Suma total de salarios del departamento: ${sumaTot.ToString()}");
                }
            }
        }

        // 11. VALIDACIÓN LÓGICA (ANY / ALL)
        // Verificar si existe ALGÚN empleado que gane más de 10,000. 
        // (Debe devolver true/false, no la lista).
        // Tu código aquí:
        public bool ResolverEjercicio11()
        {
            bool mayorADiezMil = false;
            using (var context = new AppDbContext())
            {
                foreach(var e in context.Empleados)
                {
                    if (e.Salario > 10000)
                    {
                        mayorADiezMil = true;
                    }
                }
            }
            return mayorADiezMil;
        }
    }
}