using MongoDB.Bson;
using Alyza_Activity_26666.Models;

namespace Alyza_Activity_26666.Services
{
    public interface IRestaurantService
    {
        IEnumerable<Restaurant>GetAllRestaurants();
        Restaurant? GetRestaurantById(ObjectId id);

        void AddRestaurant(Restaurant newRestaurant);
        void EditRestaurant(Restaurant updatedRestaurant);
        void DeleteRestaurant(Restaurant restaurantToDelete);
        // ...
    }

}