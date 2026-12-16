using System.ComponentModel.Design.Serialization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using TodoPro.Api.Common.Responses;
using TodoPro.Api.DTOs;
using TodoPro.Api.Services;
namespace TodoPro.Api.Controllers;

[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ApiResponse<AuthResponse>> Register(
        RegisterRequest request)

    {
        ApiResponse<AuthResponse> response = new();
        try
        {
            response.Result = await _authService.RegisterAsync(request);
            response.Status = true;
            response.Message = "Registration successfull";
        }
        catch (InvalidOperationException ex)
        {
            response.AddError("REGISTRATION_FAILED", ex.Message);
        }
        catch (MongoWriteException ex) when (
           ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
        {
            response.AddError(
                "EMAIL_ALREADY_EXISTS",
                "An account with this email already exists."
            );
        }
        return response;
    }

    [HttpPost("login")]
    public async Task<ApiResponse<AuthResponse>> Login(LoginRequest request)
    {
        ApiResponse<AuthResponse> response = new();
        try
        {
            response.Result = await _authService.LoginAsync(request);
            response.Status = true;
            response.Message = "Login Successful";
        }
        catch (UnauthorizedAccessException)
        {
            response.AddError("Invalid credential", "Invalid email or password");
        }
        return response;
    }

}

