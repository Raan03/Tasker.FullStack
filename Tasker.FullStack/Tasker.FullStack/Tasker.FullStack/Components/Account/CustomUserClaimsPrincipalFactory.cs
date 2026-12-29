using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using Tasker.FullStack.Data;

namespace Tasker.FullStack.Components.Account
{
    public class CustomUserClaimsPrincipalFactory : UserClaimsPrincipalFactory<ApplicationUser>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IOptions<IdentityOptions> _options;

        public CustomUserClaimsPrincipalFactory(UserManager<ApplicationUser> userManager, IOptions<IdentityOptions> options)
            : base(userManager, options)
        {
            _userManager = userManager;
            _options = options;
        }

        protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
        {
            var identity = await base.GenerateClaimsAsync(user);

            List<Claim> claims = [
                new Claim("FirstName", user.FirstName!),
                new Claim("LastName", user.LastName!)
            ];

            identity.AddClaims(claims);

            return identity;
        }
    }
}
