using System.ComponentModel.DataAnnotations.Schema;
using Domain.Entities;

namespace Domain.Entities
{
    public class FoodItem : BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = "Available";
        public decimal Price { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int QuantityAvailable { get; set; }
        public string Description { get; set; } = string.Empty;
        public decimal DiscountPercent { get; set; }

        // العلاقة مع المطعم
        public int RestaurantId { get; set; }
        [ForeignKey("RestaurantId")] // ── 🎯 ده السطر اللي بيشيل الـ RestaurantId1
        public Restaurant Restaurant { get; set; } = null!;

        // العلاقة مع التصنيف
        public int CategoryId { get; set; }
        [ForeignKey("CategoryId")] // ── 🎯 ده السطر اللي بيشيل الـ CategoryId1
        public Category Category { get; set; } = null!;
    }
}