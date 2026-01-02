using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TemplateApi.Util;

namespace TemplateApi.Models
{
    [Table("Curso")]
    public class Curso : TableParent
    {
        [StringLength(int.MaxValue)]
        public string? Titulo { get; set; }

        [StringLength(int.MaxValue)]
        public string? Resumen { get; set; }

        [StringLength(int.MaxValue)]
        public string? Contenido { get; set; }

        [StringLength(int.MaxValue)]
        public string? Imagen { get; set; }

        public bool? Visible { get; set; }

        public DateTime? Fecha { get; set; }
    }
}
