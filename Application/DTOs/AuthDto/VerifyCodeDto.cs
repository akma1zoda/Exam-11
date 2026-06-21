namespace Application.DTOs.AuthDto;

public class VerifyCodeDto
{
    public string Email { get; set; } = "";

    public string Code { get; set; } = "";
}