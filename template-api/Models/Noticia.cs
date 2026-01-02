using System.ComponentModel.DataAnnotations;

namespace TemplateApi.Models;

public class Noticia
{
    public int Id { get; set; }

    public Guid UniqueId { get; set; }

    [StringLength(int.MaxValue, ErrorMessage = "El título es demasiado largo")]
    public string? Titulo { get; set; }

    [StringLength(int.MaxValue, ErrorMessage = "El resumen es demasiado largo")]
    public string? Resumen { get; set; }

    [StringLength(int.MaxValue, ErrorMessage = "El contenido es demasiado largo")]
    public string? Contenido { get; set; }

    [StringLength(int.MaxValue, ErrorMessage = "La URL de la imagen es demasiado larga")]
    public string? Imagen { get; set; }

    public bool? Visible { get; set; }

    public DateTime? Fecha { get; set; }

    public DateTime Created { get; set; }

    [Required(ErrorMessage = "El autor es obligatorio")]
    public int Author { get; set; }

    public DateTime? Modified { get; set; }

    public int? Editor { get; set; }
}
