using System.ComponentModel.DataAnnotations;

namespace GameZone.Models
{
    public class Basic
    {
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
