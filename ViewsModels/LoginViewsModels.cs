using System.ComponentModel.DataAnnotations;

namespace ProyectoDiseño.ViewsModels
{
    public class LoginViewsModels
    {
        [Required(ErrorMessage = "Ingrese su correo.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(254)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su contraseña.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione el modo de acceso.")]
        [RegularExpression("^(Cliente|Administrador|Cocina|Cajero|Mesero)$",
            ErrorMessage = "Seleccione un modo de acceso válido.")]
        public string ModoAcceso { get; set; } = "Cliente";
    }
}