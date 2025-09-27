using Alyza_Activity_26666.Models;

namespace Alyza_Activity_26666.ViewModels
{
    public class ReservationAddViewModel
    {
        // --- THIS IS THE LINE THAT FIXES THE ERROR ---
        // You must add this property to the class itself.
        public string RestaurantName { get; set; }

        // This property should already be here.
        public Reservation Reservation { get; set; }
    }
}