using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Alyza_Activity_26666.Models;
using Alyza_Activity_26666.Services;
using Alyza_Activity_26666.ViewModels;

namespace Alyza_Activity_26666.Controllers
{
    public class RestaurantController : Controller
    {
        private readonly IRestaurantService _RestaurantService;

        public RestaurantController(IRestaurantService RestaurantService)
        {
            _RestaurantService = RestaurantService;
        }

        // GET: /Restaurant/// THIS IS THE FIXED CODE
public IActionResult Index()
{
    var viewModel = new RestaurantListViewModel
    {
        // The fix is to simply match the name exactly, including the capital 'R'.
        Restaurants = _RestaurantService.GetAllRestaurants() ?? new List<Restaurant>()
    };
    return View(viewModel);
}

        // GET: /Restaurant/Add
        public IActionResult Add()
        {
            return View();
        }

        // POST: /Restaurant/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                _RestaurantService.AddRestaurant(restaurant);
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        // GET: /Restaurant/Edit/5
        public IActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var restaurant = _RestaurantService.GetRestaurantById(new ObjectId(id));
            if (restaurant == null)
            {
                return NotFound();
            }
            return View(restaurant);
        }

        // POST: /Restaurant/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Restaurant restaurant)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _RestaurantService.EditRestaurant(restaurant);
                }
                catch (System.Exception)
                {
                    // You can log the exception here
                    // For now, just return the view if something goes wrong
                    return View(restaurant);
                }
                return RedirectToAction("Index");
            }
            return View(restaurant);
        }

        // GET: /Restaurant/Delete/5
        public IActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var restaurant = _RestaurantService.GetRestaurantById(new ObjectId(id));
            if (restaurant == null)
            {
                return NotFound();
            }
            return View(restaurant);
        }

        // POST: /Restaurant/Delete/5
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public IActionResult DeleteConfirmed(string Id) // <-- THE FIX: Parameter is now string Id (capital I)
{
    if (string.IsNullOrEmpty(Id))
    {
        return BadRequest();
    }

    try
    {
        // Use the correct parameter name here as well
        var objectId = new ObjectId(Id);

        var restaurantToDelete = _RestaurantService.GetRestaurantById(objectId);
        if (restaurantToDelete == null)
        {
            return NotFound();
        }

        _RestaurantService.DeleteRestaurant(restaurantToDelete);
        return RedirectToAction("Index");
    }
    catch (System.Exception)
    {
        // Use the correct parameter name here as well
        return RedirectToAction("Delete", new { id = Id });
    }
}
    }
}