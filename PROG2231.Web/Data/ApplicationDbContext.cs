using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Models;

namespace PROG2231.Web.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<PostImage> PostImages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Food" },
                new Category { CategoryId = 2, CategoryName = "Travel" },
                new Category { CategoryId = 3, CategoryName = "Lifestyle" }
            );

            builder.Entity<Tag>().HasData(
                new Tag { TagId = 1, TagName = "vacation" },
                new Tag { TagId = 2, TagName = "mountains" },
                new Tag { TagId = 3, TagName = "computer" }
            );

            builder.Entity<Post>().HasData(
                new Post
                {
                    PostId = 1,
                    PostTitle = "The Future of AI in 2025",
                    PostContent = "Artificial intelligence in 2025 is no longer just a futuristic idea—it has become an essential layer of everyday life. From personalized medical diagnostics to autonomous transportation networks, AI now powers systems that millions rely on daily. This year marks a major shift toward multimodal models, capable of processing text, images, audio, and real-time sensor data in a single unified architecture. Businesses are rapidly adopting AI-driven automation to eliminate repetitive workflows, improve decision-making speed, and expand global accessibility. At the same time, ethical considerations remain a central point of debate. Governments worldwide are now developing structured regulatory frameworks to protect user privacy and prevent misuse, while researchers push for more transparent and interpretable AI models. As we move forward, the key challenge is ensuring that the benefits of AI innovation are shared fairly—empowering individuals, supporting industries, and improving quality of life without compromising security or human oversight.",
                    BlogAuthor = "Admin",
                    CreatedAt = new DateTime(2024, 01, 01),
                    CategoryId = 3
                },
                new Post
                {
                    PostId = 2,
                    PostTitle = "Top 5 Cities to Visit This Summer",
                    PostContent = "Summer travel in 2025 has taken on a new energy as borders reopen fully and tourism surges with fresh enthusiasm. Travelers are searching for destinations that offer culture, scenery, and unforgettable experiences—all within safe and accessible environments. Among the most recommended cities this year are coastal hubs with vibrant nightlife, historic capitals filled with architectural beauty, and peaceful mountain towns that provide a perfect escape from everyday routine. Whether you're walking through cobblestone streets in Europe, exploring ancient temples in Asia, or enjoying food-filled waterfronts in North America, every city offers something unique this season. Many governments have introduced traveler-friendly digital systems that simplify entry requirements and provide real-time updates about local events and attractions. This summer is expected to be one of the biggest travel seasons of the decade, with millions planning trips that promise relaxation, adventure, and memories that last a lifetime.",
                    BlogAuthor = "Admin",
                    CreatedAt = new DateTime(2024, 01, 05),
                    CategoryId = 2
                }
            );

            builder.Entity<PostImage>().HasData(
                new PostImage
                {
                    PostImageId = 1,
                    ImageAddress = "https://images.pexels.com/photos/457882/pexels-photo-457882.jpeg",
                    PostId = 1
                },
                new PostImage{
                    PostImageId = 3, 
                    ImageAddress = "https://images.pexels.com/photos/3855951/pexels-photo-3855951.jpeg",
                    PostId = 1
                },
                new PostImage
                {
                    PostImageId = 2,
                    ImageAddress = "https://picsum.photos/650/400?image=1041",
                    PostId = 2
                }
            );

            builder.Entity<Post>()
                .HasMany(p => p.Tags)
                .WithMany(t => t.Posts)
                .UsingEntity(j => j.HasData(
                    new { PostsPostId = 1, TagsTagId = 3 },
                    new { PostsPostId = 2, TagsTagId = 1 },
                    new { PostsPostId = 2, TagsTagId = 2 }
                ));
        }
    }
}
