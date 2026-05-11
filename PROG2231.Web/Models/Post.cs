namespace PROG2231.Web.Models
{
    public class Post
    {
        public int PostId{get; set;}
        public string? PostTitle{get; set;}
        public string? PostContent{get; set;}
        public DateTime CreatedAt{get; set;}
        public string? BlogAuthor{get; set;}

        //Post has all other models. So, this acts as the core model.
        // Category(one-to-many): One category can have many post but one post has a single category.
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // Tags(Many-to-Many): A tag can be used in many posts, a post can have many tags.
        public List<Tag>? Tags { get; set; }

        // PostImage(One-to-Many): One post can have many images but a image belongs to a single post.
        public List<PostImage>? Images { get; set; }
    }
}