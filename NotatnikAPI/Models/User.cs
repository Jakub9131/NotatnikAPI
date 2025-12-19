using NotatnikAPI.Models;
using System.Collections.Generic;

namespace NotatnikAPI.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}