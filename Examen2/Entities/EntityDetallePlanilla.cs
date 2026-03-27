using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen2.Entities
{
    [Table("detalle_planillas")]
    public class EntityDetallePlanilla
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        // Clave foranea de planilla
        [Column("planilla_id")]
        public int PlanillaId { get; set; }

        [ForeignKey("PlanillaId")]
        public EntityPlanilla Planilla { get; set; }

        // Clave foranea de empleado
        [Column("empleado_id")]
        public int EmpleadoId { get; set; }

        [ForeignKey("EmpleadoId")]
        public EmpleadoEntity Empleado { get; set; }

        [Column("salario_base")]
        public decimal SalarioBase { get; set; }

        [Column("horas_extra")]
        public decimal HorasExtra { get; set; }

        [Column("monto_horas_extra")]
        public decimal MontoHorasExtra { get; set; }

        [Column("bonificaciones")]
        public decimal Bonificaciones { get; set; }

        [Column("deducciones")]
        public decimal Deducciones { get; set; }

        [Column("salario_neto")]
        public decimal SalarioNeto { get; set; }

        [StringLength(200)]
        [Column("comentarios")]
        public string Comentarios { get; set; }
    }
}