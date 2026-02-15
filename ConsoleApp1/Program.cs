using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore; // Asegúrate de tener este using
using PracticaJudicial;

namespace PracticaJudicial
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Conectando con la BD...");
            var ejercicios = new Ejercicios();

            // ABRIMOS LA CONEXIÓN AQUÍ
            //using (var db = new AppDbContext())
            //{
            //    // ---------------------------------------------------------
            //    // 1. VERIFICACIÓN E INSERCIÓN DE DATOS
            //    // ---------------------------------------------------------
            //    var listaEmpleados = db.Empleados.ToList();

            //    if (listaEmpleados.Count > 0)
            //    {
            //        Console.WriteLine($"¡ÉXITO! Se encontraron {listaEmpleados.Count} empleados en la BD.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("No hay empleados. Insertando datos de ejemplo...");

            //        // Insertamos Empleados
            //        db.Empleados.AddRange(new List<Empleado>
            //        {
            //            new Empleado { Nombre = "Ana", Edad = 28, Salario = 3000, DeptId = 2 },
            //            new Empleado { Nombre = "Carlos", Edad = 35, Salario = 1500, DeptId = 1 },
            //            new Empleado { Nombre = "Elena", Edad = 22, Salario = 3200, DeptId = 2 },
            //            new Empleado { Nombre = "Jorge", Edad = 45, Salario = 1800, DeptId = 3 },
            //            new Empleado { Nombre = "Luis", Edad = 30, Salario = 2900, DeptId = 2 }
            //        });

            //        // Insertamos Departamentos (si no existen)
            //        if (!db.Departamentos.Any())
            //        {
            //            db.Departamentos.AddRange(new List<Departamento>
            //            {
            //                new Departamento { Nombre = "Policía Judicial" },       // Id 1
            //                new Departamento { Nombre = "Desarrollo de Sistemas" }, // Id 2
            //                new Departamento { Nombre = "Recursos Humanos" }        // Id 3
            //            });
            //        }

            //        db.SaveChanges();
            //        Console.WriteLine("Datos insertados correctamente.");
            //    }

            //    // ---------------------------------------------------------
            //    // 2. INICIO DE PRÁCTICA LINQ
            //    // (Todo esto debe ocurrir DENTRO de las llaves del using)
            //    // ---------------------------------------------------------
            //    Console.WriteLine("\n--- INICIO DE PRÁCTICA LINQ ---\n");

            //    // Traemos los datos a memoria para trabajar
            //    var empleados = db.Empleados.ToList();
            //    var departamentos = db.Departamentos.ToList();

            //    // EJERCICIO 1: FILTRADO BÁSICO
            //    var ejercicio1 = empleados.Where(e => e.Salario > 2000).ToList();
            //    Console.WriteLine($"1. Empleados con sueldo > 2000: {ejercicio1.Count}");
            //    foreach (var e in ejercicio1) Console.WriteLine($" - {e.Nombre} (${e.Salario})");

            //    // EJERCICIO 2: ORDENAMIENTO
            //    var ejercicio2 = empleados
            //                        .Where(e => e.DeptId == 2)
            //                        .OrderBy(e => e.Edad)
            //                        .ToList();

            //    Console.WriteLine($"\n2. Sistemas ordenados por edad:");
            //    foreach (var e in ejercicio2) Console.WriteLine($" - {e.Nombre} ({e.Edad} años)");

            //    // EJERCICIO 3: PROYECCIÓN
            //    var nombres = empleados.Select(e => e.Nombre).ToList();
            //    Console.WriteLine($"\n3. Lista solo de nombres: {string.Join(", ", nombres)}");

            //    // EJERCICIO 4: AGREGACIÓN
            //    var totalSistemas = empleados
            //                            .Where(e => e.DeptId == 2)
            //                            .Sum(e => e.Salario);
            //    Console.WriteLine($"\n4. Gasto total en sueldos de Sistemas: ${totalSistemas}");

            //    // EJERCICIO 5: JOINS
            //    // Nota: Esto une las listas que ya tienes en memoria
            //    var reporte = empleados.Join(departamentos,
            //                                 e => e.DeptId,
            //                                 d => d.Id,
            //                                 (e, d) => new {
            //                                     Empleado = e.Nombre,
            //                                     Depto = d.Nombre
            //                                 });

            //    Console.WriteLine($"\n5. Reporte Empleado - Departamento:");
            //    foreach (var item in reporte)
            //    {
            //        Console.WriteLine($" - {item.Empleado} trabaja en {item.Depto}");
            //    }

            //}

            //ejercicios.TraerTodosLosEmpleados();


            //ejercicios.ResolverEjercicio1();
            //ejercicios.ResolverEjercicio2();
            //ejercicios.ResolverEjercicio3();
            //ejercicios.ResolverEjercicio4();
            //ejercicios.ResolverEjercicio5();
            //ejercicios.ResolverEjercicio6();
            //ejercicios.ResolverEjercicio7();
            //ejercicios.ResolverEjercicio8();
            //ejercicios.ResolverEjercicio9();
            //ejercicios.ResolverEjercicio10();
            //bool resultado = ejercicios.ResolverEjercicio11();
            //Console.WriteLine(resultado);

            var joins = new Joins();
            joins.hacerUnJoin();
        }
    } 
}