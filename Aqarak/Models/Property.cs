namespace Aqarak.Models
{
    public class Property
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public decimal Insurance { get; set; }
        public string OwnerName { get; set; }
        public string OwnerPhone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;



        [ForeignKey("User") , Required]
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }

        [ForeignKey("Governorate")]
        public int GovernorateId { get; set; }
        public Governorate Governorate { get; set; }

        virtual public ICollection<PropertyImage> Images { get; set; }
        virtual public ICollection<Favorite> Favorites { get; set; }
    }
}
