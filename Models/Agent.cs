using System.ComponentModel.DataAnnotations;

namespace Bilet17.Models
{
    public class Agent : BaseEntity
    {

        [Required, MaxLength(30)]
        public string FullName { get; set; }
        [Required]

        public string Designation {  get; set; }

        public string Description { get; set; }

        public string ImgUrl { get; set; }

    }
}
