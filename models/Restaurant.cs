namespace FoodienieApi.Models
{
    /// <summary>
    /// 餐廳資訊
    /// </summary>
    public class Restaurant
    {
        /// <summary>
        /// 餐廳ID
        /// </summary>
        public int Id { get; set; }
        /// <summary>
        /// 餐廳名稱
        /// </summary>
        public string Name { get; set; } = string.Empty;
        /// <summary>
        /// 餐廳類型
        /// </summary>
        public string FoodType { get; set; } = string.Empty;
        /// <summary>
        /// 餐廳地址
        /// </summary>
        public string Address { get; set; } = string.Empty;
        /// <summary>
        /// 餐廳緯度
        /// </summary>
        public double Latitude { get; set; }
        /// <summary>
        /// 餐廳經度
        /// </summary>
        public double Longitude { get; set; }
        /// <summary>
        /// 餐廳評分
        /// </summary>
        public double Rating { get; set; }
        /// <summary>
        /// 價格等級
        /// </summary>
        public int PriceLevel { get; set; } // 1-4 (便宜到昂貴)
        /// <summary>
        /// 是否營業中
        /// </summary>
        public bool IsOpen { get; set; }
        /// <summary>
        /// 餐廳電話
        /// </summary>
        public string? Phone { get; set; }
        /// <summary>
        /// Google Place ID
        /// </summary>
        public string? GooglePlaceId { get; set; }
    }
}