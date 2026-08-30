using Microsoft.AspNetCore.Identity;

namespace Creatoraven.Infrastructure.Authentication;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public ApplicationUser()
    {
        Id = Guid.NewGuid();
    }
}
