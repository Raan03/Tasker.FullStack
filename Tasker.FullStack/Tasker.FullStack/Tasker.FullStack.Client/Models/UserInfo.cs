using System.Security.Claims;

namespace Tasker.FullStack.Client.Models
{
    public class UserInfo
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
    }
}
