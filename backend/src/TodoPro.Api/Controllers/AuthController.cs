using System.ComponentModel.Design.Serialization;
using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;
using TodoPro.Api.Common.Responses;
using TodoPro.Api.DTOs;
using TodoPro.Api.Services;
namespace TodoPro.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<ApiResponse<AuthResponse>> Register(
    RegisterRequest request)
    {
        ApiResponse<AuthResponse> response = new();

        try
        {
            var session = await _authService.RegisterAsync(request);

            SetAuthCookies(session);

            response.Result = session.User;
            response.Status = true;
            response.Message = "Registration successful.";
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
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<ApiResponse<AuthResponse>> Login(
    LoginRequest request)
    {
        ApiResponse<AuthResponse> response = new();

        try
        {
            var session = await _authService.LoginAsync(request);

            SetAuthCookies(session);

            response.Result = session.User;
            response.Status = true;
            response.Message = "Login successful.";
        }
        catch (UnauthorizedAccessException)
        {
            response.AddError(
                "INVALID_CREDENTIALS",
                "Invalid email or password."
            );
        }

        return response;
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<ApiResponse<AuthResponse>> Refresh()
    {
        ApiResponse<AuthResponse> response = new();

        var rawToken = Request.Cookies["todopro_refresh"];

        if (string.IsNullOrWhiteSpace(rawToken))
        {
            ClearAuthCookies();
            response.AddError("REFRESH_REQUIRED", "Please log in again.");
            return response;
        }

        try
        {
            var session = await _authService.RefreshAsync(rawToken);

            SetAuthCookies(session);

            response.Result = session.User;
            response.Status = true;
            response.Message = "Session refreshed.";
        }
        catch (UnauthorizedAccessException)
        {
            ClearAuthCookies();
            response.AddError("REFRESH_FAILED", "Please log in again.");
        }

        return response;
    }

    [HttpPost("logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<ApiResponse<bool>> Logout()
    {
        ApiResponse<bool> response = new();

        var rawToken = Request.Cookies["todopro_refresh"];

        if (!string.IsNullOrWhiteSpace(rawToken))
            await _authService.LogoutAsync(rawToken);

        ClearAuthCookies();

        response.Result = true;
        response.Status = true;
        response.Message = "Logged out successfully.";

        return response;
    }

    [HttpGet("csrf")]
    [AllowAnonymous]
    public IActionResult GetCsrfToken(
    [FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);

        return Ok(new
        {
            csrfToken = tokens.RequestToken
        });
    }

      private void SetAuthCookies(IssuedSession session)
    {
        var isHttps = HttpContext.Request.IsHttps;
        var sameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax;

        var accessOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isHttps,
            SameSite = sameSite,
            Expires = session.AccessTokenExpiresAt,
            Path = "/"
        };

        var refreshOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = isHttps,
            SameSite = sameSite,
            Expires = session.RefreshTokenExpiresAt,
            Path = "/api/auth"
        };

        Response.Cookies.Append(
            "todopro_access",
            session.AccessToken,
            accessOptions
        );

        Response.Cookies.Append(
            "todopro_refresh",
            session.RefreshToken,
            refreshOptions
        );
    }

    private void ClearAuthCookies()
    {
        var isHttps = Request.IsHttps;
        var sameSite = isHttps ? SameSiteMode.None : SameSiteMode.Lax;

        Response.Cookies.Delete("todopro_access", new CookieOptions
        {
            Path = "/",
            Secure = isHttps,
            SameSite = sameSite
        });

        Response.Cookies.Delete("todopro_refresh", new CookieOptions
        {
            Path = "/api/auth",
            Secure = isHttps,
            SameSite = sameSite
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ApiResponse<AuthResponse>> Me()
    {
        var userId = User.FindFirstValue(
            ClaimTypes.NameIdentifier
        );

        var user = await _authService.GetCurrentUserAsync(userId!);

        if (user is null)
            return ApiResponse<AuthResponse>.Failure(
                "User not found.",
                "USER_NOT_FOUND"
            );

        return ApiResponse<AuthResponse>.Success(
            user,
            "Current user fetched."
        );
    }

}

