using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using Alyza_Activity_26666.Models;

namespace Alyza_Activity_26666.Services
{
    public class ReservationService : IReservationService
    {
        private readonly RestaurantReservationDbContext _restaurantDbContext;

        public ReservationService(RestaurantReservationDbContext restaurantDbContext)
        {
            _restaurantDbContext = restaurantDbContext;
        }

        public IEnumerable<Reservation> GetAllReservations()
        {
            // Replaced NotImplementedException with the actual database query
            return _restaurantDbContext.Reservations.OrderByDescending(r => r.date).ToList();
        }

        public Reservation GetReservationById(ObjectId id)
        {
            // Replaced NotImplementedException with the actual database query
            var reservation = _restaurantDbContext.Reservations.FirstOrDefault(r => r.Id == id);
            return reservation ?? throw new ArgumentException("Reservation not found.");
        }

        public void AddReservation(Reservation newReservation)
        {
            var bookedRestaurant = _restaurantDbContext.Restaurants.FirstOrDefault(c => c.Id == newReservation.RestaurantId);
            if (bookedRestaurant == null)
            {
                throw new ArgumentException("The restaurant to be reserved cannot be found.");
            }
            newReservation.RestaurantName = bookedRestaurant.name;
            _restaurantDbContext.Reservations.Add(newReservation);
            _restaurantDbContext.SaveChanges();
        }

        public void EditReservation(Reservation updatedReservation)
        {
            var reservationToUpdate = _restaurantDbContext.Reservations.FirstOrDefault(r => r.Id == updatedReservation.Id);
            if (reservationToUpdate == null)
            {
                throw new ArgumentException("The reservation to update cannot be found.");
            }

            // Update editable fields
            reservationToUpdate.Name = updatedReservation.Name;
            reservationToUpdate.Mobile = updatedReservation.Mobile;
            reservationToUpdate.date = updatedReservation.date;

            // Keep RestaurantId/RestaurantName unchanged unless explicitly changed upstream
            // reservationToUpdate.RestaurantId = updatedReservation.RestaurantId;
            // reservationToUpdate.RestaurantName = updatedReservation.RestaurantName;

            _restaurantDbContext.Reservations.Update(reservationToUpdate);
            _restaurantDbContext.SaveChanges();
        }
        
        public void DeleteReservation(Reservation reservation)
        {
            var reservationToDelete = _restaurantDbContext.Reservations.FirstOrDefault(b => b.Id == reservation.Id);
            if (reservationToDelete != null)
            {
                _restaurantDbContext.Reservations.Remove(reservationToDelete);
                _restaurantDbContext.SaveChanges();
            }
            else
            {
                throw new ArgumentException("The reservation to delete cannot be found.");
            }
        }
    }
}