using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace PracticaJudicial
{
    public class AppDbContext : DbContext
    {
        // Aquí le dices qué tablas tienes
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Aquí va tu cadena de conexión a SQL Server
            options.UseSqlServer(@"Server=.\SQLEXPRESS;Database=PracticaJudicialDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
