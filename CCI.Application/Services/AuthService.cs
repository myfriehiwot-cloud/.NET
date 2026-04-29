using CCI.Application.DTOs.Auth;
using CCI.Application.Interfaces;
using CCI.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace CCI.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IConfiguration _configuration;

    public AuthService(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IConfiguration configuration)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await _userRepository.ExistsByEmailAsync(request.UserEmail))
        {
            throw new ApplicationException("User with this email already exists");
        }

        var user = new User
        {
            UserName = request.UserName,
            UserEmail = request.UserEmail,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            ProfilePhoto = request.ProfilePhoto
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        var defaultRole = await _roleRepository.GetByNameAsync("User");
        if (defaultRole != null)
        {
            await _roleRepository.AddUserRoleAsync(new UserRole
            {
                UserId = user.Id,
                RoleId = defaultRole.Id
            });
            await _roleRepository.SaveChangesAsync();
        }

        var accessToken = await GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = await MapUserToDTO(user)
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.UserEmail);

        if (user == null)
        {
            throw new ApplicationException("Invalid email or password");
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new ApplicationException("Invalid email or password");
        }

        if (user.IsAccountLocked)
        {
            throw new ApplicationException("Account is locked. Please contact administrator");
        }

        user.LoginAttempts = 0;
        user.LastLoginAt = DateTime.UtcNow;

        var accessToken = await GenerateJwtToken(user);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            User = await MapUserToDTO(user)
        };
    }

    public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
    {
        var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);

        if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            throw new ApplicationException("Invalid or expired refresh token");
        }

        var newAccessToken = await GenerateJwtToken(user);
        var newRefreshToken = GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
        await _userRepository.SaveChangesAsync();

        return new AuthResponse
        {
            AccessToken = newAccessToken,
            RefreshToken = newRefreshToken,
            User = await MapUserToDTO(user)
        };
    }

    public async Task LogoutAsync(long userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user != null)
        {
            user.RefreshToken = null;
            user.RefreshTokenExpiryTime = null;
            await _userRepository.SaveChangesAsync();
        }
    }

    private async Task<string> GenerateJwtToken(User user)
    {
        var roles = await _roleRepository.GetUserRolesAsync(user.Id);
        var privileges = await _roleRepository.GetUserPrivilegesAsync(user.Id);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.UserEmail),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim("IsSuperAdmin", user.IsSuperAdmin.ToString())
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role.Name));
        }

        foreach (var privilege in privileges)
        {
            claims.Add(new Claim("Permission", privilege.Action));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    private async Task<UserDTO> MapUserToDTO(User user)
    {
        var roles = await _roleRepository.GetUserRolesAsync(user.Id);
        var privileges = await _roleRepository.GetUserPrivilegesAsync(user.Id);

        return new UserDTO
        {
            Id = user.Id,
            UserName = user.UserName,
            UserEmail = user.UserEmail,
            ProfilePhoto = user.ProfilePhoto,
            IsSuperAdmin = user.IsSuperAdmin,
            IsAccountLocked = user.IsAccountLocked,
            LastLoginAt = user.LastLoginAt,
            Roles = roles.Select(r => r.Name).ToList(),
            Privileges = privileges.Select(p => p.Action).ToList()
        };
    }
}