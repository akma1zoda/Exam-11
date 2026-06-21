namespace Application.DTOs.AuthDto;

public class ResetPasswordDto
{
    public string Email { get; set; } = "";

    public string Code { get; set; } = "";

    public string NewPassword { get; set; } = "";
}