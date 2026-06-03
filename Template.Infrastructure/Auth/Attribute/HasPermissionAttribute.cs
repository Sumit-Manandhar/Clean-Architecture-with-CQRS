using Microsoft.AspNetCore.Authorization;
using Template.Shared.Authorization;

namespace Template.Infrastructure.Auth.Attribute
{
    public sealed class HasPermissionAttribute : AuthorizeAttribute
    {
        public HasPermissionAttribute(string action, string resource)
        {
            Policy = DefaultPermission.NameFor(action, resource);
        }
    }
}
