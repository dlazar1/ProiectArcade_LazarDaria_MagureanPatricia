using System.ComponentModel.DataAnnotations;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Models
{
    public class Activity
    {
        public int ID { get; set; }

        [Display(Name = "Activity Name")]
        public string Name { get; set; }

        [Display(Name = "Minimum Duration (minutes)")]
        public int MinDuration { get; set; } = 30;

        [Display(Name = "Maximum Duration (minutes)")]
        public int MaxDuration { get; set; } = 120;
    }
}
