using System.ComponentModel.DataAnnotations;
using NotatnikAPI.Models;

namespace NotatnikAPI.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        public string Content { get; set; } = string.Empty;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
    }
}