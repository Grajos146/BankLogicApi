using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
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

        [AllowAnonymous]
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

        [AllowAnonymous]
        [HttpGet]
        [Route("profiles")]
        public async Task<IActionResult> GetProfiles()
        {
            if (User == null)
            {
                return NotFound("");
            }

            try
            {
                var profiles = await _profileService.GetProfilesAsync();
                return Ok(profiles);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest("ex.Message");
            }
        }

        [AllowAnonymous]
        [HttpPost]
        [Route("update/{userId:guid}")]
        public async Task<IActionResult> UpdateProfile(Guid userId, [FromBody] UpdateProfileDto updateDto)
        {
            try
            {
                var profile = await _profileService.UpdateProfileAsync(userId, updateDto);
                return NoContent();
            }
            catch
            {
                throw;
            }
        }
    }
}
