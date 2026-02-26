using Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Http;
using System.Data;
using Microsoft.Data.SqlClient;

namespace API
{
    public class QueryDto
    {
        public string Condition { get; set; }
        public List<SimpleSqlParameter> Parameters { get; set; }
    }

    [RoutePrefix("viewmodel")]
    public class ViewModelController : ApiController
    {
        public ViewModelController()
        {
        }

        // User Service Operations

        // GET: api/viewmodel/GetUser
        [HttpGet]
        [Route("GetUser/{id}")]
        public IHttpActionResult GetUser(int id)
        {
            try
            {
                var user = ViewModelServiceClient.Instance.GetUser(id);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error getting user: {ex.Message}"));
            }
        }

        // GET: api/viewmodel/GetUserByName
        [HttpGet]
        [Route("GetUserByName/{name}")]
        public IHttpActionResult GetUserByName(string name)
        {
            try
            {
                var user = ViewModelServiceClient.Instance.GetUserByName(name);
                if (user == null)
                {
                    return NotFound();
                }
                return Ok(user);
            }
            catch (Exception ex)
            {
                return InternalServerError(new Exception($"Error getting user by name: {ex.Message}"));
            }
        }

        // GET: api/viewmodel/GetPreviousGames
        [HttpGet]
        [Route("GetPreviousGames/{userID}/{amount}")]
        public IHttpActionResult GetPreviousGames(int userID, int amount)
        {
            try
            {
                GameLogList previousGames = ViewModelServiceClient.Instance.GetPreviousGames(userID, amount);
                return Ok(previousGames);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return InternalServerError(new Exception($"Error retrieving previous games: {ex.Message}"));
            }
        }
    }
}
