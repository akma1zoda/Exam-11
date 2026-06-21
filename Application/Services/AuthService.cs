using Application.DTOs.UserDto;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.DTOs.AuthDto;
using Application.DTOs.Settings;
using Application.Interfaces.Repository;


namespace Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IOptions<JwtSettings> jwtSettings,
    IJwtTokenService jwtToken,
    IEmailService emailService,
    ILogger<AuthService> logger) : IAuthService
{
    private readonly JwtSettings _jwtSettings = jwtSettings.Value;

    public async Task<Result<string>> RegisterAsync(RegisterDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.FullName))
            {
                return Result<string>.Fail("FullName is required");
            }
            if (string.IsNullOrWhiteSpace(dto.Email))
            {
                return Result<string>.Fail("Email is required");
            }
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
            {
                return Result<string>.Fail("Password must be at least 6 characters");
            }
            var existing = await userRepository.GetByEmailAsync(dto.Email);
            if (existing != null)
            {
                return Result<string>.Fail("User with this email already exists");
            }
            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = passwordHash,
                Role = dto.Role,
                IsActive = true
            };

            await userRepository.AddAsync(user);

            return Result<string>.Ok("Registered successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error registration");
            return Result<string>.Fail("Error Registration");
        }
    }

    public async Task<Result<UserInfoDto>> LoginAsync(LoginDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                return Result<UserInfoDto>.Fail("Invalid email or password");
            }
            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
            if (!isPasswordValid)
            {
                return Result<UserInfoDto>.Fail("Invalid email or password");
            }
            if (!user.IsActive)
            {
                return Result<UserInfoDto>.Fail("Account is deactivated");
            }
            var token = jwtToken.GenerateTokenAsync(user);

            return Result<UserInfoDto>.Ok(new UserInfoDto
            {
                AccessToken = token,
                User = new GetUserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    FullName = user.FullName,
                    Role = user.Role
                }
            });
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error login");
            return Result<UserInfoDto>.Fail("Error Login ");
        }
    }

    public async Task<Result<string>> ChangePasswordAsync(int id, ChangePasswordDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.NewPassword) || dto.NewPassword.Length < 6)
            {
                return Result<string>.Fail("New password must be at least 6 characters");
            }
            var user = await userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return Result<string>.Fail("User not found");
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            await userRepository.UpdateAsync(user);

            return Result<string>.Ok("Password changed successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error changing password");
            return Result<string>.Fail("Error changing password");
        }
    }

    public async Task<Result<string>> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                return Result<string>.Fail("User not found");
            }
            var code = new Random().Next(100000, 999999).ToString();

            user.ResetCode = code;
            user.ResetCodeExpiresAt = DateTime.UtcNow.AddMinutes(15);

            await userRepository.UpdateAsync(user);

            await emailService.SendAsync(new EmailMessageDto
            {
                To = dto.Email,
                Subject = "Reset password",
                Body = $"<h1>Your code: {code}</h1><p>Code Works 15 minutes.</p>"
            });

            return Result<string>.Ok("Reset code sent to email");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error sending reset code");
            return Result<string>.Fail("Error sending reset code");
        }
    }

    public async Task<Result<bool>> VerifyCodeAsync(VerifyCodeDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                return Result<bool>.Fail("User not found");
            }
            if (user.ResetCode != dto.Code)
            {
                return Result<bool>.Fail("Invalid code");
            }
            if (user.ResetCodeExpiresAt < DateTime.UtcNow)
            {
                return Result<bool>.Fail("Code expired");
            }
            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error Verifying Code");
            return Result<bool>.Fail("Error verifying code");
        }
    }

    public async Task<Result<string>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        try
        {
            var user = await userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
            {
                return Result<string>.Fail("User not found");
            }
            if (user.ResetCode != dto.Code)
            {
                return Result<string>.Fail("Invalid code");
            }
            if (user.ResetCodeExpiresAt < DateTime.UtcNow)
            {
                return Result<string>.Fail("Code expired");
            }
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            user.ResetCode = null!;
            user.ResetCodeExpiresAt = DateTime.MinValue;

            await userRepository.UpdateAsync(user);

            return Result<string>.Ok("Password reset successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error reseting password");
            return Result<string>.Fail("Error resetting password");
        }
    }
}