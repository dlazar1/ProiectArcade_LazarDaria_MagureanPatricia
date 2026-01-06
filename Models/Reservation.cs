using System;
using System.ComponentModel.DataAnnotations;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Models
{
    public class Reservation
    {
        public int ID { get; set; }

        [Required]
        public int ResourceID { get; set; }
        public Resource Resource { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [Required]
        [Display(Name = "Start Time")]
        public TimeSpan StartTime { get; set; }

        [Required]
        [Range(30, 120, ErrorMessage = "Duration must be between 30 and 120 minutes")]
        [Display(Name = "Duration (minutes)")]
        public int DurationMinutes { get; set; }
        [Required]
        public string UserEmail { get; set; }

    }
}
