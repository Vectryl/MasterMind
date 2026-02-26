using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using Model;

namespace API.Controllers
{
    [RoutePrefix("admin")]
    public class DesktopControlAppController : ApiController
    {
        public DesktopControlAppController()
        {
        }

        private bool IsUserAdmin(string sessionToken)
        {
            try
            {
                User user = AccountServiceClient.Instance.GetUser(sessionToken);
                return user.IsAdmin;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to check if user is admin. DesktopControlAppController.line24");
                return false;
            }
        }

        // GET: api/admin/IsServerLive
        [HttpPost]
        [Route("IsServerLive")]
        public IHttpActionResult IsServerLive([FromBody] string sessionToken)
        {
            if (!IsUserAdmin(sessionToken))
                return NotFound();
            return Ok(true);
        }

        // POST: api/admin/MatchmakingStart
        [HttpPost]
        [Route("MatchmakingStart")]
        public IHttpActionResult MatchmakingStart([FromBody] string sessionToken)
        {
            if (!IsUserAdmin(sessionToken))
                return NotFound();
            try
            {
                // Start the matchmaking process
                MatchmakingServiceClient.Instance.Start();
                return Ok("Matchmaking started.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message} DesktopControlAppController.line46");
                return InternalServerError(new Exception($"Error starting matchmaking: {ex.Message}"));
            }
        }

        // POST: api/admin/MatchmakingStop
        [HttpPost]
        [Route("MatchmakingStop")]
        public IHttpActionResult MatchmakingStop([FromBody] string sessionToken)
        {
            if (!IsUserAdmin(sessionToken))
                return NotFound();
            try
            {
                // Stop the matchmaking process
                MatchmakingServiceClient.Instance.Stop();
                return Ok("Matchmaking stopped.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex.Message} DesktopControlAppController.line66");
                return InternalServerError(new Exception($"Error stopping matchmaking: {ex.Message}"));
            }
        }

        // POST: api/admin/GetUser
        [HttpPost]
        [Route("GetUser")]
        public IHttpActionResult GetUser([FromBody] GetUserRequest request)
        {
            Console.WriteLine("here");
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();
            Console.WriteLine("here1");
            try
            {
                var user = ViewModelServiceClient.Instance.GetUser(request.Id);
                if (user == null)
                    return NotFound();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error getting user: {ex.Message}"));
            }
        }

        // POST: api/admin/GetUserByName
        [HttpPost]
        [Route("GetUserByName")]
        public IHttpActionResult GetUserByName([FromBody] GetUserByNameRequest request)
        {
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();

            try
            {
                var user = ViewModelServiceClient.Instance.GetUserByName(request.Name);
                if (user == null)
                    return NotFound();
                return Ok(user);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error getting user by name: {ex.Message}"));
            }
        }

        // POST: api/admin/GetUsersByRange
        [HttpPost]
        [Route("GetUsersByRange")]
        public IHttpActionResult GetUsersByRange([FromBody] GetUsersByRangeRequest request)
        {
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();

            try
            {
                var users = ViewModelServiceClient.Instance.GetUsersByRange(request.StartID, request.EndID);
                if (users == null)
                    return NotFound();
                return Ok(users);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error getting user: {ex.Message}"));
            }
        }

        // POST: api/admin/InsertUser
        [HttpPost]
        [Route("InsertUser")]
        public IHttpActionResult InsertUser([FromBody] InsertUserRequest request)
        {
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();

            try
            {
                int userId = ViewModelServiceClient.Instance.InsertUser(request.User);
                return Ok(userId);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error inserting user: {ex.Message}"));
            }
        }

        // PUT: api/admin/UpdateUser
        [HttpPut]
        [Route("UpdateUser")]
        public IHttpActionResult UpdateUser([FromBody] UpdateUserRequest request)
        {
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();

            try
            {
                int result = ViewModelServiceClient.Instance.UpdateUser(request.User);
                return Ok($"User updated with result: {result}");
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error updating user: {ex.Message}"));
            }
        }

        // PUT: api/admin/UpdateUserElo
        [HttpPut]
        [Route("UpdateUserElo")]
        public IHttpActionResult UpdateUserElo([FromBody] UpdateUserEloRequest request)
        {
            if (!IsUserAdmin(request.SessionToken))
                return NotFound();

            try
            {
                int result = ViewModelServiceClient.Instance.UpdateUserElo(request.User, request.TimeControl);
                return Ok($"User Elo updated with result: {result}");
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error updating user Elo: {ex.Message}"));
            }
        }
    }

    public class GetUserRequest
    {
        public int Id { get; set; }
        public string SessionToken { get; set; }
    }

    public class GetUserByNameRequest
    {
        public string Name { get; set; }
        public string SessionToken { get; set; }
    }

    public class GetUsersByRangeRequest
    {
        public string SessionToken { get; set; }
        public int StartID { get; set; }
        public int EndID { get; set; }
    }

    public class InsertUserRequest
    {
        public User User { get; set; }
        public string SessionToken { get; set; }
    }

    public class UpdateUserRequest
    {
        public User User { get; set; }
        public string SessionToken { get; set; }
    }

    public class UpdateUserEloRequest
    {
        public User User { get; set; }
        public int TimeControl { get; set; }
        public string SessionToken { get; set; }
    }
}