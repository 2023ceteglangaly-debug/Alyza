using MongoDB.Bson;
using MongoDB.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Alyza_Activity_26666.Models
{
    [Collection("reservations")]
    public class Reservation
    {
        public ObjectId Id { get; set; }

        public ObjectId RestaurantId { get; set; }

        public string? RestaurantName { get; set; }

        // --- NEW PROPERTIES ADDED HERE ---

        [Required(ErrorMessage = "Your name is required.")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "A mobile number is required.")]
        [Display(Name = "Mobile Number")]
        public string Mobile { get; set; }

        // --- END OF NEW PROPERTIES ---

        [Required(ErrorMessage = "The date and time is required to make this reservation")]
        [Display(Name = "Date")]
        public DateTime date { get; set; }
    }
}