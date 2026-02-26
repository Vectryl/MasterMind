using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using Microsoft.Extensions.Logging;
using Model;

namespace API.Controllers
{
    [RoutePrefix("mobileapp")]
    public class MobileAppController : ApiController
    {
        public MobileAppController() { }

        [HttpGet]
        [Route("TestConnection")]
        public IHttpActionResult Get() {
            Console.WriteLine("reached. servercontroller");
            return Ok("here");
        }

        [HttpPost]
        [Route("UpdateProfile")]
        public async Task<IHttpActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            try
            {
                var user = AccountServiceClient.Instance.GetUser(request.SessionToken);
                if (user == null)
                    return Ok(new ApiResponse<int> { Success = false, Error = "Invalid session", Data = -2 });

                if (!Hash.VerifyPassword(request.CurrentPassword, user.Password))
                    return Ok(new ApiResponse<int> { Success = false, Error = "Invalid password", Data = -1 });

                user.Name = request.Name;
                user.Email = request.Email;
                user.Password = request.NewPassword;

                var updateResult = ViewModelServiceClient.Instance.UpdateUser(user);

                if (updateResult == 0)
                {
                    var updatedUser = ViewModelServiceClient.Instance.GetUser(user.ID);
                    AccountServiceClient.Instance.UpdateUser(updatedUser);
                }
                else
                {
                     AccountServiceClient.Instance.UpdateUser(user);
                }

                return Ok(new ApiResponse<int> { Success = true, Data = 0 });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating profile: {ex}");
                return Ok(new ApiResponse<int>
                {
                    Success = false,
                    Error = "Internal server error",
                    Data = -2
                });
            }
        }
    }
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
    }
    public class UpdateProfileRequest
    {
        public string SessionToken { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
    }
}