using System.ComponentModel.DataAnnotations;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Models
{
    public class Resource
    {
        public int ID { get; set; }

        [Required]
        [Display(Name = "Resource Code")]
        public string Code { get; set; }

        [Required]
        [Display(Name = "Activity")]
        public int ActivityID { get; set; }

        public Activity Activity { get; set; }
    }
}
