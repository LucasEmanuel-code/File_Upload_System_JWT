using System;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

[Route("api/auth")]
[ApiController]

public class AuthControllers : ControllerBase
{
   private readonly IAuthService _authService;

    public AuthControllers(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterDTO dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Password is required.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");

            var token = _authService.Register(dto.Email, dto.Password);
            return Ok(new { Token = token });
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost("login")]
    public IActionResult Login(LoginDTO dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest("Password is required.");
            
            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Email is required.");
                
            var token = _authService.Login(dto.Email, dto.Password);
            return Ok(new { Token = token });
        }
        catch (Exception ex)
        {
            return Unauthorized(ex.Message);
        }
    }
}