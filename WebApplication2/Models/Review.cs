using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication2.Models
{
    public class Review
    {
        public int ReviewId { get; set; }

        [Required]
        public int ProductId { get; set; }
        public Product? Product { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Range(1, 5, ErrorMessage = "La note doit être entre 1 et 5")]
        [Display(Name = "Note")]
        public int Rating { get; set; }

        [Display(Name = "Commentaire")]
        [StringLength(1000)]
        public string? Comment { get; set; }

        [Display(Name = "Date de création")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Approuvé")]
        public bool IsApproved { get; set; } = false;
    }
}



