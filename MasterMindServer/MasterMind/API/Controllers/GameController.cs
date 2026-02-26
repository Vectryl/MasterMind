using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace API.Controllers
{
    [RoutePrefix("game")]
    public class GameController : ApiController
    {
        // Constructor (using the static instance of ViewModelServiceClient)
        public GameController()
        {
        }

        [HttpGet]
        [Route("Get/{sessionToken}")]
        public IHttpActionResult Get(string sessionToken)
        {
            try
            {
                GameLog gameLog = GameServiceClient.Instance.Get(sessionToken);
                return Ok(gameLog);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("AddGame")]
        public IHttpActionResult AddGame([FromBody] GameLog game)
        {
            try
            {
                if (game == null)
                {
                    Console.WriteLine("Received null game data.");
                    return BadRequest("Invalid game data.");
                }
                GameServiceClient.Instance.AddGame(game);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("UpdatePlayer")]
        public IHttpActionResult UpdatePlayer([FromBody] UpdatePlayerRequest request)
        {
            try
            {
                string result = GameServiceClient.Instance.UpdatePlayer(request.SessionToken, request.Turn);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("FinishGame")]
        public IHttpActionResult FinishGame([FromBody] string sessionToken)
        {
            try
            {
                GameServiceClient.Instance.FinishGame(sessionToken);
                return Ok("Game finished successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("End")]
        public IHttpActionResult End([FromBody] string sessionToken)
        {
            try
            {
                GameServiceClient.Instance.End(sessionToken);
                return Ok("Player session ended successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }

        [HttpPost]
        [Route("Forfeit")]
        public IHttpActionResult Forfeit([FromBody] string sessionToken)
        {
            try
            {
                GameServiceClient.Instance.Forfeit(sessionToken);
                return Ok("Player Forfieted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(ex);
            }
        }
    }
    // Request models for API
    public class UpdatePlayerRequest
    {
        public string SessionToken { get; set; }
        public GameTurn Turn { get; set; }
    }

    public class UpdateBotRequest
    {
        public string SessionToken { get; set; }
        public GameTurn Turn { get; set; }
    }
}