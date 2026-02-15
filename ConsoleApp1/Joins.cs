using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PracticaJudicial
{
    public class Joins
    {
        public void hacerUnJoin()
        {
            using(var cont = new AppDbContext())
            {
                var query = cont.Empleados.Join(cont.Departamentos, e => e.DeptId, d => d.Id, (e, d) => new
                {
                    e.Id,
                    e.Nombre,
                    e.Salario,
                    e.Edad,
                    Departamento = d.Nombre
                }).ToList();

                //var opciones = new JsonSerializerOptions { WriteIndented = true }; // Para que se vea bonito
                //string json = JsonSerializer.Serialize(query, opciones);
                //Console.WriteLine(json); forma de verlo en formato JSON.
                Console.WriteLine($" {"ID",-5} | {"Nombre",-15} | {"Edad",-5} | {"Departamento",-15} | {"Salario",12}");
                Console.WriteLine(new string('-', 65));

                foreach (var item in query)
                {
                   Console.WriteLine($"{item.Id,-5} | {item.Nombre,-15} | {item.Edad,-5} | {item.Departamento,-15} | {item.Salario,12:C}");
                }
            }
        }
    }
}
