using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;
using Tasker.FullStack.Data;
using Tasker.FullStack.Models;

namespace Tasker.FullStack.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class UploadsController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public UploadsController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("{id:guid}")]
        [OutputCache(VaryByRouteValueNames = ["id"], Duration = 60 * 60 * 24)]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "No file was found in DB")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Returns a file from DB.", Type = typeof(FileContentResult))]
        public async Task<IActionResult> GetImage(Guid id, CancellationToken cancellationToken = default)
        {
            ImageUpload? img = await _dbContext.Images.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

            if (img is null)
            {
                return NotFound();
            }

            return File(img.Data!, img.Type!);
        }
    }
}
