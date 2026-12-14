using System.ComponentModel.DataAnnotations;

namespace InternTrack.Models
{
    public class SystemSetting
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Key { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Value { get; set; } = string.Empty;
    }
}