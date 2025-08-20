using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GhostPayroll.Api.Domain.Entities;
using GhostPayroll.Api.DTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace GhostPayroll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<AppUser> _userMgr;
    private readonly SignInManager<AppUser> _signInMgr;
    private readonly IConfiguration _cfg;

    public AuthController(UserManager<AppUser> um, SignInManager<AppUser> sm, IConfiguration cfg)
        => (_userMgr, _signInMgr, _cfg) = (um, sm, cfg);

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest req)
    {
        var user = await _userMgr.FindByEmailAsync(req.Email);
        if (user == null) return Unauthorized();

        var ok = await _signInMgr.CheckPasswordSignInAsync(user, req.Password, false);
        if (!ok.Succeeded) return Unauthorized();

        var roles = await _userMgr.GetRolesAsync(user);
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email!),
            new(ClaimTypes.Name, user.FullName ?? user.Email!),
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cfg["Jwt:Key"]!));
        var token = new JwtSecurityToken(
            issuer: _cfg["Jwt:Issuer"],
            audience: _cfg["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(12),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        var jwt = new JwtSecurityTokenHandler().WriteToken(token);
        return Ok(new LoginResponse(jwt, user.FullName ?? "", roles.ToArray()));
    }
}
