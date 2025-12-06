using BankApp.WebApi.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileServices _profileService;

        public ProfileController(IProfileServices profileService)
        {
            _profileService = profileService;
        }

        [HttpGet]
        [Route("profile/{userId:guid}")]
        public async Task<IActionResult> GetUserProfile(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentNullException("A valid userId must be provided in the URL");
            }

            try
            {
                var profile = await _profileService.GetProfileAsync(userId);
                return Ok(profile);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
