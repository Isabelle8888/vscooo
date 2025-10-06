using System.ComponentModel.DataAnnotations;

namespace VscoApi.Models
{
    public class Foto
    {
        [Key]
        public int Id { get; set; }
        public string Autor { get; set; }
        public string Url { get; set; }
        public int Curtidas { get; set; } = 0;
    }
}
