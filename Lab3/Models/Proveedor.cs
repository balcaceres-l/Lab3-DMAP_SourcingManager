using System.ComponentModel.DataAnnotations;

namespace Lab3.Models
{
    public class Proveedor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre del proveedor es obligatorio.")]
        [StringLength(60, ErrorMessage = "El nombre del proveedor no puede exceder los 60 caracteres.")]
        public string name { get; set; }
        [Required]
        [StringLength(20)]
        public string RucOUni { get; set; }
        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        public string? email { get; set; }
        [Phone]
        public string? phone { get; set; }
        public string? address { get; set; }
        [Required(ErrorMessage = "Selecciona una categoria")]
        public int CategoriaProveedorId { get; set; }
        public CategoriaProveedor? CategoriaProveedor
        {
            get; set;
        }
    }
}
