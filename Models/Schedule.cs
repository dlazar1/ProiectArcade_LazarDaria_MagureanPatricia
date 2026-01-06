using System;
using System.ComponentModel.DataAnnotations;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Models
{
    public class Schedule
    {
        public int ID { get; set; }

        [Display(Name = "Day Type")]
        public string DayType { get; set; } // Weekday / Weekend

        [Display(Name = "Opening Time")]
        public TimeSpan OpenTime { get; set; }

        [Display(Name = "Closing Time")]
        public TimeSpan CloseTime { get; set; }
    }
}
