using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Alyza_Activity_26666.Models;
using Alyza_Activity_26666.Services;
using Alyza_Activity_26666.ViewModels;

namespace Alyza_Activity_26666.Controllers
{
    public class ReservationController : Controller
    {
        private readonly IReservationService _ReservationService;
        private readonly IRestaurantService _RestaurantService;
        public
        ReservationController(IReservationService ReservationService, IRestaurantService
        RestaurantService)
        {
            _ReservationService = ReservationService;
            _RestaurantService =  RestaurantService;

        }
        public IActionResult Index()
        {
            ReservationListViewModel
            viewModel = new ReservationListViewModel()
            {
                Reservations = _ReservationService.GetAllReservations()
            };
            return View(viewModel);
        }
       public IActionResult Add(ObjectId restaurantId)
{
    var selectedRestaurant = _RestaurantService.GetRestaurantById(restaurantId);
    
    // It's good practice to check if the restaurant exists
    if (selectedRestaurant == null)
    {
        return NotFound(); 
    }

    ReservationAddViewModel reservationAddViewModel = new ReservationAddViewModel();

    // --- THIS IS THE FIX ---
    // This line populates the property that your View is looking for.
    reservationAddViewModel.RestaurantName = selectedRestaurant.name;

    // This part correctly sets up the inner Reservation object for the form
    reservationAddViewModel.Reservation = new Reservation();
    reservationAddViewModel.Reservation.RestaurantId = selectedRestaurant.Id;
    reservationAddViewModel.Reservation.RestaurantName = selectedRestaurant.name;
    reservationAddViewModel.Reservation.date = DateTime.UtcNow;
    
    return View(reservationAddViewModel);
}
        [HttpPost]
public IActionResult Add(ReservationAddViewModel reservationAddViewModel)
{
    // This new code saves ALL the information from the form,
    // including the new Name and Mobile fields.
    Reservation newReservation = new()
    {
        RestaurantId = reservationAddViewModel.Reservation.RestaurantId,
        RestaurantName = reservationAddViewModel.Reservation.RestaurantName,
        Name = reservationAddViewModel.Reservation.Name, // Saves the customer's name
        Mobile = reservationAddViewModel.Reservation.Mobile, // Saves the customer's mobile
        date = reservationAddViewModel.Reservation.date,
    };

    _ReservationService.AddReservation(newReservation);
    return RedirectToAction("Index");
}
        public IActionResult Edit(string Id)
        {
            if (Id == null ||
            string.IsNullOrEmpty(Id))

            {
                return NotFound();
            }
            var selectedReservation = _ReservationService.GetReservationById(new ObjectId(Id));
            return View(selectedReservation);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Reservation reservation)
        {
            if (reservation == null || reservation.Id == ObjectId.Empty)
            {
                ModelState.AddModelError(string.Empty, "Invalid reservation id.");
                return View(reservation);
            }

            if (!ModelState.IsValid)
            {
                return View(reservation);
            }

            try
            {
                _ReservationService.EditReservation(reservation);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Updating the reservation failed, please try again! Error: {ex.Message}");
                return View(reservation);
            }
        }

public IActionResult Delete(string Id)
        {
            if (Id == null ||
            string.IsNullOrEmpty(Id))
            {
                return NotFound();
            }
            var selectedReservation =
            _ReservationService.GetReservationById(
            new ObjectId(Id));
            return View(selectedReservation);
        }
        [HttpPost]
        public IActionResult
        Delete(Reservation reservation)
        {
            if (reservation.Id == null)
            {
                ViewData["ErrorMessage"] =
                "Deleting the reservation failed, invalid ID!";
            return View();
            }

            try
            {
                _ReservationService.DeleteReservation(reservation);
                TempData["ReservationDeleted"]
                = "Reservation deleted successfully";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewData["ErrorMessage"] =
                $"Deleting the reservation failed, please try again! Error: { ex.Message}";
            }
var selectedRestaurant =
_ReservationService.GetReservationById(
reservation.Id);
                return View(selectedRestaurant);
            }
        }

    }