using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROG2231.Web.Data;
using PROG2231.Web.Models;

namespace PROG2231.Web.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostImagesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PostImagesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IEnumerable<PostImage>> GetImages()
        {
            return await _context.PostImages.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PostImage>> GetImage(int id)
        {
            var image = await _context.PostImages.FindAsync(id);
            if (image == null)
                return NotFound();

            return image;
        }

        [HttpPost]
        public async Task<ActionResult<PostImage>> CreateImage(PostImage img)
        {
            _context.PostImages.Add(img);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetImage), new { id = img.PostImageId }, img);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteImage(int id)
        {
            var image = await _context.PostImages.FindAsync(id);
            if (image == null)
                return NotFound();

            _context.PostImages.Remove(image);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
