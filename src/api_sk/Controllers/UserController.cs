using api_sk.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace api_sk.Controllers;


[Route("api/[controller]")]
[ApiController]
public class UserController(IUserService userService, ILogger<UserController> logger) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        logger.LogInformation("Getting all users.");
        var result = await userService.GetAllUsersAsync();
        return Ok(result);
    }

    [HttpGet]
    [Route("{userId}")]
    public async Task<IActionResult> GetUserById(int userId)
    {
        logger.LogInformation("Getting user by ID: {UserId}", userId);
        var result = await userService.GetUserBasedOnIdAsync(userId);
        if (result is null)
        {
            logger.LogWarning("User with ID {UserId} not found.", userId);
            return NotFound();
        }
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserDto userDto)
    {
        logger.LogInformation("Creating user with username: {UserName}", userDto.UserName);
        var userInserted = await userService.CreateUserAsync(userDto);
        return CreatedAtAction(nameof(GetUserById), new { userId = userInserted.Id }, userInserted);
    }

    [HttpPut]
    [Route("{userId}")]
    public async Task<IActionResult> UpdateUser(int userId, [FromBody] UserDto userDto)
    {
        logger.LogInformation("Updating user with ID: {UserId}", userId);
        var isUpdated = await userService.UpdateUserAsync(userDto, userId);
        if (!isUpdated)
        {
            logger.LogWarning("User with ID {UserId} not found for update.", userId);
            return NotFound(new { message = $"User with ID {userId} not found for update." });
        }
        return Ok(new { message = $"User with ID {userId} updated successfully." });
    }

    [HttpDelete]
    [Route("{userId}")]
    public async Task<IActionResult> DeleteUser(int userId)
    {
        logger.LogInformation("Deleting user with ID: {UserId}", userId);
        var isDeleted = await userService.DeleteUserAsync(userId);
        if (!isDeleted)
        {
            logger.LogWarning("User with ID {UserId} not found for deletion.", userId);
            return NotFound(new { message = $"User with ID {userId} not found for delete." });
        }
        return Ok(new { message = $"User with ID {userId} deleted successfully." });
    }
}
