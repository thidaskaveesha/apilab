using apilab_svs.Application.DTOs;
using apilab_svs.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace apilab_svs.Controllers { 

    [ApiController]
    [Route("api/[controller]")]
    public class VerifyUserController : Controller
    {
        private readonly IVerifyUser _verifyUser;

        public VerifyUserController(IVerifyUser verifyUser)
        {
            _verifyUser = verifyUser;
        }

        [HttpPost("verify")]
        public async Task<IActionResult> VerifyUser(VerifyUserRequest request)
        {
            try
            {
                bool verificationResult = await _verifyUser.VerifyUser(request);

                if (verificationResult)
                {
                    return Ok(new
                    {
                        status = true,
                        message = "User verification successful."
                    });
                }
                else
                {
                    return Unauthorized(new
                    {
                        status = false,
                        message = "User verification failed. Invalid token or username."
                    });
                }

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    status = false,
                    message = "An error occurred while verifying the user.",
                    error = ex.Message
                });

            }
        }
    }
}
