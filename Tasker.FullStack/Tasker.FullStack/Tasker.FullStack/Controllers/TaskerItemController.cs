using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tasker.FullStack.Client.Models;
using Tasker.FullStack.Data;
using Tasker.FullStack.Models;

namespace Tasker.FullStack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TaskerItemController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly UserManager<ApplicationUser> _userManager;

        public TaskerItemController(ApplicationDbContext dbContext, UserManager<ApplicationUser> userManager)
        {
            this._dbContext = dbContext;
            this._userManager = userManager;
        }

        [HttpPost]
        [ProducesResponseType<TaskItem>(StatusCodes.Status200OK, Description = "Returns the saved TaskItem.")]
        public async Task<ActionResult<TaskItem>> CreateTaskItem([FromBody] TaskItem ti, CancellationToken cancellationToken = default)
        {
            DbTaskerItem dti = new()
            {
                Title = ti.Title,
                IsCompleted = ti.IsCompleted,
                UserId = _userManager.GetUserId(User)
            };

            _dbContext.TaskerItems.Add(dti);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetTask), new { id = dti.Id  }, dti);
        }

        [HttpGet]
        [ProducesResponseType<IEnumerable<TaskItem>>(StatusCodes.Status200OK, Description = "Returns a list of saved TaskItems for the given user.")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks(CancellationToken cancellationToken = default)
        {
            return await _dbContext.TaskerItems
                .Where(d => d.UserId == _userManager.GetUserId(User))
                .ToListAsync(cancellationToken);
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType<TaskItem>(StatusCodes.Status200OK, Description = "The TaskItem by Id.")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Taskitem was not found or does not belong to the user.")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTask([FromRoute]Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dbContext.TaskerItems
                .SingleOrDefaultAsync(d => d.Id == id && d.UserId == _userManager.GetUserId(User), cancellationToken: cancellationToken);

            if (result is null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Updating TaskItem was succesful.")]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Description = "Supplied Id was not equal to supplemented TaskItem id")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Supplied Id was not found in database or did not belong to the user.")]

        public async Task<IActionResult> UpdateTask([FromRoute]Guid id, [FromBody]TaskItem ti, CancellationToken cancellationToken = default)
        {
            // does id exist?
            if (ti?.Id != id)
            {
                return BadRequest();
            }

            var dbItem = await _dbContext.TaskerItems.FirstOrDefaultAsync(d => d.Id == id && d.UserId == _userManager.GetUserId(User), cancellationToken: cancellationToken);

            if (dbItem == null) 
            {
                return NotFound();
            }

            dbItem.Title = ti.Title;
            dbItem.IsCompleted = ti.IsCompleted;

            _dbContext.TaskerItems.Update(dbItem);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();   
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Description = "Deleting TaskItem was succesful.")]
        [ProducesResponseType(StatusCodes.Status404NotFound, Description = "Supplied Id was not found in database or did not belong to the user.")]
        public async Task<IActionResult> DeleteTask([FromRoute]Guid id, CancellationToken cancellationToken = default)
        {
            var item = await _dbContext.TaskerItems.FirstOrDefaultAsync(d => d.Id == id && d.UserId == _userManager.GetUserId(User));

            if (item is null)
            {
                return NotFound();
            }

            _dbContext.TaskerItems.Remove(item);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
