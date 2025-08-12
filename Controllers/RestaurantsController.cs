using Microsoft.AspNetCore.Mvc;
using FoodienieApi.Models;

namespace FoodienieApi.Controllers
{
    /// <summary>
    /// 餐廳相關Api
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RestaurantsController : ControllerBase
    {
        /// <summary>
        /// 取得附近餐廳
        /// </summary>
        /// <param name="lat">緯度</param>
        /// <param name="lon">經度</param>
        /// <param name="foodType">食物類型</param>
        /// <returns>附近餐廳列表</returns>
        [HttpGet("nearby/{lat}/{lon}/{foodType}")]
        public IActionResult GetNearbyRestaurants(double lat, double lon, string foodType)
        {
            // 模擬附近餐廳資料
            var nearbyRestaurants = new List<Restaurant>
            {
                new Restaurant
                {
                    Id = 1,
                    Name = "美味餐廳",
                    FoodType = foodType,
                    Address = "台北市信義區信義路五段7號",
                    Latitude = lat + 0.001,
                    Longitude = lon + 0.001,
                    Rating = 4.5,
                    PriceLevel = 2,
                    IsOpen = true,
                    Phone = "02-1234-5678",
                    GooglePlaceId = "ChIJExample123"
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "經典小吃",
                    FoodType = foodType,
                    Address = "台北市中山區中山北路二段39號",
                    Latitude = lat + 0.002,
                    Longitude = lon - 0.001,
                    Rating = 4.2,
                    PriceLevel = 1,
                    IsOpen = true,
                    Phone = "02-2345-6789",
                    GooglePlaceId = "ChIJExample456"
                }
            };

            return Ok(new { restaurants = nearbyRestaurants, total = nearbyRestaurants.Count });
        }

        /// <summary>
        /// 取得用戶收藏餐廳
        /// </summary>
        /// <param name="user_id">用戶ID</param>
        /// <returns>用戶收藏餐廳列表</returns>
        [HttpGet("favorite/{user_id}")]
        public IActionResult GetUserFavoriteRestaurants(int user_id)
        {
            // 模擬用戶收藏的餐廳資料
            var favoriteRestaurants = new List<Restaurant>
            {
                                new Restaurant
                {
                    Id = 1,
                    Name = "美味餐廳",
                    FoodType = "中式",
                    Address = "台北市信義區信義路五段7號",
                    Latitude = 25.033,
                    Longitude = 121.5645,
                    Rating = 4.5,
                    PriceLevel = 2,
                    IsOpen = true,
                    Phone = "02-1234-5678",
                    GooglePlaceId = "ChIJExample123"
                },
                new Restaurant
                {
                    Id = 2,
                    Name = "經典小吃",
                    FoodType = "台灣小吃",
                    Address = "台北市中山區中山北路二段39號",
                    Latitude = 25.034,
                    Longitude = 121.5635,
                    Rating = 4.2,
                    PriceLevel = 1,
                    IsOpen = true,
                    Phone = "02-2345-6789",
                    GooglePlaceId = "ChIJExample456"
                }
            };

            return Ok(new { favorites = favoriteRestaurants, total = favoriteRestaurants.Count });
        }
    }
}