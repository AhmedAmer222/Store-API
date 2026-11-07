using Microsoft.AspNetCore.Authorization;

namespace StoreAPI.Authorization
{
    public class UserOwnerOrAdminRequirement : IAuthorizationRequirement
    {
    }
}
