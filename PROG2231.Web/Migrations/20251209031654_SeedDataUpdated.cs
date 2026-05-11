using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PROG2231.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 1,
                column: "PostContent",
                value: "Artificial intelligence in 2025 is no longer just a futuristic idea—it has become an essential layer of everyday life. From personalized medical diagnostics to autonomous transportation networks, AI now powers systems that millions rely on daily. This year marks a major shift toward multimodal models, capable of processing text, images, audio, and real-time sensor data in a single unified architecture. Businesses are rapidly adopting AI-driven automation to eliminate repetitive workflows, improve decision-making speed, and expand global accessibility. At the same time, ethical considerations remain a central point of debate. Governments worldwide are now developing structured regulatory frameworks to protect user privacy and prevent misuse, while researchers push for more transparent and interpretable AI models. As we move forward, the key challenge is ensuring that the benefits of AI innovation are shared fairly—empowering individuals, supporting industries, and improving quality of life without compromising security or human oversight.");

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 2,
                column: "PostContent",
                value: "Summer travel in 2025 has taken on a new energy as borders reopen fully and tourism surges with fresh enthusiasm. Travelers are searching for destinations that offer culture, scenery, and unforgettable experiences—all within safe and accessible environments. Among the most recommended cities this year are coastal hubs with vibrant nightlife, historic capitals filled with architectural beauty, and peaceful mountain towns that provide a perfect escape from everyday routine. Whether you're walking through cobblestone streets in Europe, exploring ancient temples in Asia, or enjoying food-filled waterfronts in North America, every city offers something unique this season. Many governments have introduced traveler-friendly digital systems that simplify entry requirements and provide real-time updates about local events and attractions. This summer is expected to be one of the biggest travel seasons of the decade, with millions planning trips that promise relaxation, adventure, and memories that last a lifetime.");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 1,
                column: "PostContent",
                value: "Artificial intelligence continues to grow rapidly...");

            migrationBuilder.UpdateData(
                table: "Posts",
                keyColumn: "PostId",
                keyValue: 2,
                column: "PostContent",
                value: "Travel is back! Here are the best cities...");
        }
    }
}
