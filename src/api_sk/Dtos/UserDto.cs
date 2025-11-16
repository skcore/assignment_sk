using System.ComponentModel.DataAnnotations;

namespace api_sk.Dtos;

public class UserDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "User name is required.")]
    public required string UserName { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [RegularExpression(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        ErrorMessage = "Invalid email format."
    )]
    public required string Email { get; set; }
    public DateTime? CreateDateTime { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime? UpdatedDateTime { get; set; }
    public int? UpdatedBy { get; set; }
}

