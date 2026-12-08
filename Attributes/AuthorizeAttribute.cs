using FCIT.BITF24A.Web.DB_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;

namespace FCIT.BITF24A.Web.Attributes
{
    public class AuthorizeAttribute : Attribute, IAsyncActionFilter
    {
        private readonly string _role;
        public AuthorizeAttribute(string role)
        {
            _role = role;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var loginKey = context.HttpContext.Request.Headers["x-login-key"].FirstOrDefault();

            var dbContext = context.HttpContext.RequestServices.GetService<Bitf24aDbContext>();

            var users = dbContext.Users
                .Where(x => x.LoginKey == loginKey)
                .ToList();

            if (users.Count > 0)
            {
                var userId = users.First().Id;

                var userRoles = dbContext.UserRoles
                    .Where(x => x.UserId == userId)
                    .ToList();

                if (userRoles.Count > 0)
                {
                    var roleIds = userRoles.Select(x => x.RoleId).ToList();

                    var count = dbContext.Roles.Where(x => roleIds.Contains(x.Id)
                        && x.Code == _role).Count();

                    if (count > 0)
                    {
                        await next();
                    }
                }
            }

            context.Result = new ForbidResult();
        }
    }
}
