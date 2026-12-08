using FCIT.BITF24A.Web.Attributes;
using FCIT.BITF24A.Web.DB_Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace FCIT.BITF24A.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RbacController : ControllerBase
    {
        private readonly Bitf24aDbContext _dbContext;

        public RbacController(Bitf24aDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [Authorize("admin")]
        [HttpGet, Route("admin-only-two")]
        public string TheSecondApiWithAdminAccess()
        {
            return "hello";
        }

        [HttpGet, Route("TheApiWithAdminAccess")]
        public string TheApiWithAdminAccess(
            [FromHeader(Name = "username")] string username
            )
        {
            var users = _dbContext.Users
                .Where(x => x.Username == username)
                .ToList();

            if(users.Count > 0)
            {
                var userId = users.First().Id;

                var userRoles = _dbContext.UserRoles
                    .Where(x => x.UserId == userId)
                    .ToList();

                if (userRoles.Count > 0)
                {
                    var roleIds = userRoles.Select(x => x.RoleId).ToList();

                    var count = _dbContext.Roles.Where(x => roleIds.Contains(x.Id) && x.Code == "admin").Count();

                    if (count > 0)
                    {
                        return "You are authorized to use this API";
                    }
                }
            }

            return "403 - Unauthorized";
        }

        [HttpGet, Route("ApiForViewerAccess")]
        public string ApiForViewerAccess(
            [FromHeader(Name = "username")] string username
            )
        {
            var users = _dbContext.Users
                .Where(x => x.Username == username)
                .ToList();

            if (users.Count > 0)
            {
                var userId = users[0].Id;

                var userRoles = _dbContext.UserRoles
                    .Where(x => x.UserId == userId)
                    .ToList();

                if (userRoles.Count > 0)
                {
                    var roleIds = userRoles.Select(x => x.RoleId).ToList();

                    var count = _dbContext.Roles
                        .Where(x => roleIds.Contains(x.Id) && x.Code == "viewer")
                        .Count();

                    if (count > 0)
                    {
                        return "You are authorized to use this API.";
                    }
                }
            }

            return "403 - Unauthorized";
        }
    }
}
