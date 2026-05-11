namespace PROG2231.Web.Models
{
    public class PostImage
    {
        public int PostImageId { get; set; }
        public string? ImageAddress { get; set; }
        //Foreign key 
        public int PostId { get; set; }
        //Navigation Property
        public Post? Post { get; set; }
    }
}