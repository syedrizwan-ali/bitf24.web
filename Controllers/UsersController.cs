using FCIT.BITF24A.Web.DB_Models;
using FCIT.BITF24A.Web.RequestObjects;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FCIT.BITF24A.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly Bitf24aDbContext _dbContext;

        public UsersController(Bitf24aDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet, Route("Health")]
        public bool Health() => true;

        [HttpPost, Route("Login")]
        public string Login(LoginObj obj)
        {
            if (obj == null)
            {
                throw new Exception("No data found");
            } 

            var user = _dbContext.Users
                .Where(x => x.Username == obj.Username 
                && x.Password == obj.Password)
                .FirstOrDefault();
            
            if (user != null)
            {
                user.LoginKey = Guid.NewGuid().ToString();

                _dbContext.SaveChanges();

                return user.LoginKey;
            }

            throw new AccessViolationException();
        }
    }
}
