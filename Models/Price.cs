using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProiectArcade_LazarDaria_MagureanPatricia.Models
{
    public class Price
    {
        public int ID { get; set; }

        public int ActivityID { get; set; }

        [ValidateNever]
        public Activity Activity { get; set; }

        [Column(TypeName = "decimal(6,2)")]
        public decimal PricePerHour { get; set; }
    }
}
