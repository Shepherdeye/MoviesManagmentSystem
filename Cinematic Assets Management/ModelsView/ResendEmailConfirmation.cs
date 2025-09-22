using System.ComponentModel.DataAnnotations;

namespace Cinematic_Assets_Management.ModelsView
{
    public class ResendEmailConfirmationVM
    {
        public int Id { get; set; }
        [Required]
        public string UserNameOrEmail { get; set; } = string.Empty;
    }
}
