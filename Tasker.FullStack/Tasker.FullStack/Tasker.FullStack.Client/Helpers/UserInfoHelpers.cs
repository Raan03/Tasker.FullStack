using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using Tasker.FullStack.Client.Models;

namespace Tasker.FullStack.Client.Helpers
{
    public static class UserInfoHelpers
    {
        public static UserInfo? GetUserInfo(this AuthenticationState? authState)
        {
            if (authState is null)
            {
                return null;
            }

            ClaimsPrincipal user = authState.User;

            try
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)!.Value;
                var email = user.FindFirst(ClaimTypes.Email)!.Value;
                var firstName = user.FindFirst("FirstName")!.Value;
                var lastName = user.FindFirst("LastName")!.Value;

                return new UserInfo
                {
                    Email = email,
                    FirstName = firstName,
                    LastName = lastName,
                    UserId = userId
                };
            }
            catch
            {
                return null;
            }
        }
    }
}
