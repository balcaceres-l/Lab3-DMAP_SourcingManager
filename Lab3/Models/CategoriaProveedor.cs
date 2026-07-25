using System.ComponentModel.DataAnnotations;

namespace Lab3.Models
{
    public class CategoriaProveedor
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "El nombre de la categoría es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre de la categoría no puede exceder los 100 caracteres.")]
        public string name { get; set; }
        public ICollection<Proveedor> Proveedores
        {
            get; set;
        }
    }
}
