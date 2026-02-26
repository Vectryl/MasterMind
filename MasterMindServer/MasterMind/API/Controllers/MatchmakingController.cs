using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Web;
using System.Web.Http;

namespace API.Controllers
{
    [RoutePrefix("matchmaking")]
    public class MatchmakingController : ApiController
    {
        public MatchmakingController()
        {
        }

        // POST: api/matchmaking/GetMatchmakingData
        [HttpGet]
        [Route("GetMatchmakingData")]
        public IHttpActionResult GetMatchmakingData()
        {
            try
            {
                MatchmakingData data = MatchmakingServiceClient.Instance.GetMatchmakingData();

                return Ok(data);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Getting MatchmakingData Error: {ex.Message}");
                return InternalServerError();
            }
        }


        // POST: api/matchmaking/AddPlayer
        [HttpPost]
        [Route("AddPlayer")]
        public IHttpActionResult AddPlayer([FromBody] User player)
        {
            try
            {
                // Add a player to matchmaking
                MatchmakingServiceClient.Instance.AddPlayer(player);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError();
            }
        }

        // POST: api/matchmaking/RemovePlayer
        [HttpPost]
        [Route("RemovePlayer")]
        public IHttpActionResult RemovePlayer([FromBody] User player)
        {
            if (player == null)
            {
                return BadRequest("Player data is required");
            }

            bool success;
            try
            {
                // Remove a player from matchmaking
                success = MatchmakingServiceClient.Instance.RemovePlayer(player);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError();
            }
            return Ok(success);
        }
    }
}