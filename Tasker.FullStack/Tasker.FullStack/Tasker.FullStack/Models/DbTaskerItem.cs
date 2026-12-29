using System.ComponentModel.DataAnnotations;
using Tasker.FullStack.Client.Models;
using Tasker.FullStack.Data;

namespace Tasker.FullStack.Models
{
    public class DbTaskerItem : TaskItem
    {
        [Required]
        public string? UserId { get; set; }
        public virtual ApplicationUser User { get; set; }
    }
}
