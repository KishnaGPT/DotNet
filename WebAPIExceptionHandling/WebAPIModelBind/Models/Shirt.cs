using System.ComponentModel.DataAnnotations;
using WebAPIModelBind.Models.Validations;

namespace WebAPIModelBind.Models
{
    public class Shirt
    {
        public int Id { get; set; }
        [Required]
        public string? Brand { get; set; }
        [Required]
        public string? Color { get; set; }
        [Shirt_CorrectSizing]
        public int? Size { get; set; }
        [Required]
        public string? Gender { get; set; }
        public int? Price { get; set; }

    }
}
