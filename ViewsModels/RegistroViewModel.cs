using System.ComponentModel.DataAnnotations;

namespace ProyectoDiseño.ViewsModels
{
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "Ingrese sus nombres.")]
        [StringLength(100)]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "El nombre no puede contener números.")]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese sus apellidos.")]
        [StringLength(100)]
        [RegularExpression(@"^[^\d]+$", ErrorMessage = "Los apellidos no pueden contener números.")]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su correo.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(254)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese una contraseña.")]
        [StringLength(128, MinimumLength = 12,
            ErrorMessage = "La contraseña debe tener entre 12 y 128 caracteres.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme su contraseña.")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password),
            ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}