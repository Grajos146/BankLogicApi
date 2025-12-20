using BankApp.WebApi.Models.DTOs;
using BankApp.WebApi.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountServices _accountServices;

        public AccountController(IAccountServices accountServices)
        {
            _accountServices = accountServices;
        }
        
        [AllowAnonymous]
        [HttpPost("create/{userId:guid}")]
        public async Task<IActionResult> Create(
            Guid userId,
            [FromBody] CreateAccountDto createAccountDto
        )
        {
            if (userId == Guid.Empty)
            {
                return BadRequest("A valid user identifier must be provided in the URL.");
            }

            var account = await _accountServices.CreateAccountAsync(userId, createAccountDto);

            return Created(account.AccountId.ToString(), account);
        }

        [AllowAnonymous]
        [HttpGet("get_myaccount/{accountId:guid}")]
        public async Task<IActionResult> Get(Guid accountId)
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest("A valid accountId must be provided in the URL.");
            }

            try
            {
                var account = await _accountServices.GetUserByAccountIdAsync(accountId);

                return Ok(account);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }


        [AllowAnonymous]
        [HttpGet("get_accounts/{userId:guid}")]
        public async Task<IActionResult> GetAll(Guid userId)
        {
            if (userId == Guid.Empty)
            {
                return BadRequest("A valid userId must be provided in the URL.");
            }

            var accounts = await _accountServices.GetAccountsByUserIdAsync(userId);

            return Ok(accounts);
        }
    }
}
