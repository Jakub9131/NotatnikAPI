using System.ComponentModel.DataAnnotations;

namespace NotatnikAPI.DTOs
{
    public class CreateUpdateNoteDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
    }
}