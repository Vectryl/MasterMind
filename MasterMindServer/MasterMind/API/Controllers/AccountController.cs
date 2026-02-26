using Model;
using System;
using System.Web;
using System.Web.Http;
using System.Web.Http.Routing;

namespace API.Controllers
{
    [RoutePrefix("account")]
    public class AccountController : ApiController
    {
        public AccountController()
        {
        }

        [HttpPost]
        [Route("Login")]
        public IHttpActionResult Login([FromBody] string data)
        {
            try
            {
                string email = data.Split(',')[0];
                string password = data.Split(',')[1];

                User user = ViewModelServiceClient.Instance.GetUserLogin(email, password);

                if (user == null)
                    return NotFound();

                Guid sessionToken = AccountServiceClient.Instance.AddPlayer(user);

                return Ok(sessionToken.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error Logging in player: {ex.Message} with data {data}");
                return InternalServerError();
            }
        }

        [HttpPost]
        [Route("SignUp")]
        public IHttpActionResult SignUp([FromBody] string data)
        {
            try
            {
                string name = data.Split(',')[0];
                string email = data.Split(',')[1];
                string password = data.Split(',')[2];

                User user = new User(name, email, password, 1000, 1000, 1000, 0, DateTime.Now);

                user.ID = ViewModelServiceClient.Instance.InsertUser(user);

                if (user.ID < 7) // starting id is 6, there is 1 systemUser and 5 bots. its not changing.
                    return NotFound();

                Guid sessionToken = AccountServiceClient.Instance.AddPlayer(user);

                return Ok(sessionToken);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error signing up player: {ex.Message} with data {data}");
                return InternalServerError();
            }
        }

        [HttpPost]
        [Route("UpdateInformation")]
        public IHttpActionResult UpdateInformation([FromBody] User user)
        {
            try
            {
                if (user.ID != AccountServiceClient.Instance.GetUser(user.SessionToken).ID)
                    throw new Exception("");

                if (ViewModelServiceClient.Instance.UpdateUser(user) == 0)
                    AccountServiceClient.Instance.UpdateUser(ViewModelServiceClient.Instance.GetUser(user.ID));
                else
                    AccountServiceClient.Instance.UpdateUser(user);

                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError();
            }
        }

        [HttpPost]
        [Route("UpdatePassword")]
        public IHttpActionResult UpdatePassword([FromBody] User user)
        {
            try
            {
                if (user.ID != AccountServiceClient.Instance.GetUser(user.SessionToken).ID)
                    throw new Exception("");

                if (ViewModelServiceClient.Instance.UpdateUser(user) == 0)
                    AccountServiceClient.Instance.UpdateUser(ViewModelServiceClient.Instance.GetUser(user.ID));
                else
                    AccountServiceClient.Instance.UpdateUser(user);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError();
            }
        }
    }
}