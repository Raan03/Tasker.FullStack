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
            await _dbContext.SaveChangesAsync();

            return Ok();
        }

        [HttpGet]
        [ProducesResponseType<IEnumerable<TaskItem>>(StatusCodes.Status200OK, Description = "Returns a list of saved TaskItems for the given user.")]
        public async Task<ActionResult<IEnumerable<TaskItem>>> GetTasks(CancellationToken cancellationToken = default)
        {
            return await _dbContext.TaskerItems
                .Where(d => d.UserId == _userManager.GetUserId(User))
                .Select(d => new TaskItem { Id = d.Id, IsCompleted = d.IsCompleted, Title = d.Title })
                .ToListAsync(cancellationToken);
        }

        //[HttpPut]
        //public async Task<IActionResult> UpdateTask(TaskItem ti, CancellationToken cancellationToken)
        //{

        //}
    }
}
