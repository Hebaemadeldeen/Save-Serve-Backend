using Domain.Entities.OrderEntities;

namespace Domain.Entities
{
    public class Consumer : BaseEntity<int>
    {
        public int Age { get; set; }
        public string PreferredPaymentMethod { get; set; }
        public string UserId { get; set; }

        //public User User { get; set; }
        public ICollection<Order> Orders { get; set; }
        public string Gender { get; set; }
    }

}
