using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MVC_Seguimiento3.Models;

public class Curso
{
    [BindNever]
    public int Id { get; set; }   

    [Required(ErrorMessage = "La categoría es obligatoria.")]
    [StringLength(60)]
    public string Categoria { get; set; } = "";

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100)]
    public string Nombre { get; set; } = "";

    [Required(ErrorMessage = "La duración es obligatoria.")]
    [StringLength(30)]
    public string Duracion { get; set; } = "";

    [Required(ErrorMessage = "El horario es obligatorio.")]
    [StringLength(80)]
    public string Horario { get; set; } = "";

    [Range(0, 100000000, ErrorMessage = "El precio debe ser un valor válido.")]
    public decimal Precio { get; set; }

    //Un curso tiene muchas inscripciones.
    [BindNever]
    [ValidateNever]
    public ICollection<Inscripcion> Inscripciones { get; set; } = new List<Inscripcion>();
}