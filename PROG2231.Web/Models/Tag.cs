namespace PROG2231.Web.Models
{
    public class Tag
    {
        public int TagId { get; set; }
        public string? TagName { get; set; }

        //Tags -> Post has many-to-many relationship
        public List<Post>? Posts { get; set; }
    }
}