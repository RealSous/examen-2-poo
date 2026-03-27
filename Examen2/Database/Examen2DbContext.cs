using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen2.Entities;

namespace Examen2.Database
{
    public class Examen2DbContext : DbContext
    {

        public Examen2DbContext(DbContextOptions options) : base(options)
        {
            
        }

        public DbSet<EmpleadoEntity> Empleados { get; set; }
        public DbSet<EntityPlanilla> Planillas { get; set; }
        public DbSet<EntityDetallePlanilla> DetallePlanillas { get; set; }

    }
}
