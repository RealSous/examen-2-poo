using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Examen2.Entities
{
    [Table("empleados")]
    public class EmpleadoEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        [Column("nombre")]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        [Column("apellido")]
        public string Apellido { get; set; }

        [Required]
        [StringLength(20)]
        [Column("documento")]
        public string Documento { get; set; }

        [Column("fecha_contratacion")]
        public DateTime FechaContratacion { get; set; }

        [StringLength(50)]
        [Column("departamento")]
        public string Departamento { get; set; }

        [StringLength(50)]
        [Column("puesto_trabajo")]
        public string PuestoTrabajo { get; set; }

        [Column("salario_base")]
        public decimal SalarioBase { get; set; }

        [Column("activo")]
        public bool Activo { get; set; }
    }
}
