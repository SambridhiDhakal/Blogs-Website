namespace PROG2231.Web.Models
{
    public class Category
    {
        public int CategoryId{get; set;}
        public string? CategoryName{get; set;}
        public string? Description{get; set;}

        //Post -> Category has one-to-many relationship
        public List<Post>? Posts{get; set;}
    }
}