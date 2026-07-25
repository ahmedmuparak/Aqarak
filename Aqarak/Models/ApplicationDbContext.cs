using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace Aqarak.Models
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Property> Properties { get; set; }
        public DbSet<PropertyImage> PropertyImages { get; set; }
        public DbSet<Favorite> FavoriteLists { get; set; }
        public DbSet<Governorate> Governorates { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Property>()
                .HasOne(p => p.User)
                .WithMany(u => u.Properties)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Favorite>()
                .HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Customer)
                .WithMany()
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasOne(c => c.Owner)
                .WithMany()
                .HasForeignKey(c => c.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Conversation>()
                .HasIndex(c => new
                {
                    c.PropertyId,
                    c.CustomerId,
                    c.OwnerId
                })
    .IsUnique();

            modelBuilder.Entity<Category>().HasData(new Category[]
            {
                new Category { Id = 1, Name = "محل" },
                new Category { Id = 2, Name = "شقه سكنيه" },
                new Category { Id = 3, Name = "منزل كامل" },
            });

            modelBuilder.Entity<Governorate>().HasData(new Governorate[]
            {
                new Governorate { Id = 1, Name = "القاهرة" },
                new Governorate { Id = 2, Name = "الجيزة" },
                new Governorate { Id = 3, Name = "الإسكندرية" },
                new Governorate { Id = 4, Name = "الدقهلية" },
                new Governorate { Id = 5, Name = "البحر الأحمر" },
                new Governorate { Id = 6, Name = "البحيرة" },
                new Governorate { Id = 7, Name = "الفيوم" },
                new Governorate { Id = 8, Name = "الغربية" },
                new Governorate { Id = 9, Name = "الإسماعيلية" },
                new Governorate { Id = 10, Name = "المنوفية" },
                new Governorate { Id = 11, Name = "المنيا" },
                new Governorate { Id = 12, Name = "القليوبية" },
                new Governorate { Id = 13, Name = "الوادي الجديد" },
                new Governorate { Id = 14, Name = "السويس" },
                new Governorate { Id = 15, Name = "أسوان" },
                new Governorate { Id = 16, Name = "أسيوط" },
                new Governorate { Id = 17, Name = "بني سويف" },
                new Governorate { Id = 18, Name = "بورسعيد" },
                new Governorate { Id = 19, Name = "دمياط" },
                new Governorate { Id = 20, Name = "الشرقية" },
                new Governorate { Id = 21, Name = "جنوب سيناء" },
                new Governorate { Id = 22, Name = "كفر الشيخ" },
                new Governorate { Id = 23, Name = "مطروح" },
                new Governorate { Id = 24, Name = "الأقصر" },
                new Governorate { Id = 25, Name = "قنا" },
                new Governorate { Id = 26, Name = "شمال سيناء" },
                new Governorate { Id = 27, Name = "سوهاج" },

            });
        }
    }
}
