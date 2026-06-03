using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Template.Application.Contracts.Persistence.Users;
using Template.Application.Features.Auth.DTos;
using Template.Domain.Entity.Users.DatabaseObject;
using Template.Infrastructure.Persistance;
using Template.Shared.CommonModels;
using Template.Shared.Extensions;

namespace Template.Infrastructure.Repository.Users
{
    public class UserAuthService : IUserAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;
        public UserAuthService(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _configuration = configuration;
            _roleManager = roleManager;
        }

        public async Task<ResponseModel<TokenResponseDTO>> GetTokenAsync(LoginRequestDto model)
        {

            var user = await _userManager.FindByEmailAsync(model.UserName);
            if (user == null)
            {
                user = await _userManager.FindByNameAsync(model.UserName.Trim().Normalize());
                if (user == null)
                    return new ResponseModel<TokenResponseDTO>
                    {
                        StatusCode = System.Net.HttpStatusCode.Unauthorized,
                        Message = "Invalid Login Attempt"
                    };
            }
            var result = await _userManager.CheckPasswordAsync(user, model.Password);

            if (!result)
            {
                return new ResponseModel<TokenResponseDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Message = "Invalid Login Attempt"
                };
            }
            return await GenerateTokens(user);

        }
        public async Task<ResponseModel<TokenResponseDTO>> CreateUser(RegisterRequestModel request)
        {
            var existingUser = await _userManager.FindByEmailAsync(request.Email);

            if (existingUser != null)
            {
                return new ResponseModel<TokenResponseDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Message = "Email Address Already taken"
                };
            }
            var user = new ApplicationUser
            {
                FirstName = request.FirstName,
                MiddleName = request.MiddleName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Username
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                return new ResponseModel<TokenResponseDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.BadRequest,
                    Message = "Registration Failed Please try again later"
                };
            }
            return await GenerateTokens(user);
        }

        public async Task<ResponseModel<TokenResponseDTO>> RefreshTokenAsync(string userId, string refreshToken)
        {
            var existingToken = _context.RefreshTokens.FirstOrDefault(x => x.Token == refreshToken && x.UserId == userId);
            if (existingToken == null || existingToken.IsRevoked || existingToken.ExpiresAt < DateTime.UtcNow)
            {
                return new ResponseModel<TokenResponseDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Message = "Invalid Refresh Token"
                };
            }
            var user = await _userManager.FindByIdAsync(existingToken.UserId);
            if (user == null)
            {
                return new ResponseModel<TokenResponseDTO>
                {
                    StatusCode = System.Net.HttpStatusCode.Unauthorized,
                    Message = "Invalid Refresh Token"
                };
            }
            existingToken.IsRevoked = true;
            _context.RefreshTokens.Update(existingToken);
            await _context.SaveChangesAsync();
            return await GenerateTokens(user);
        }
        private async Task<string> GenerateRefreshToken(ApplicationUser user)
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();

            rng.GetBytes(randomBytes);
            var Rftokens = Convert.ToBase64String(randomBytes);

            var refreshtoken = new RefreshToken
            {
                UserId = user.Id,
                Token = Rftokens,
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };
            _context.RefreshTokens.Add(refreshtoken);
            await _context.SaveChangesAsync();
            return refreshtoken.Token;
        }
        private async Task<ResponseModel<TokenResponseDTO>> GenerateTokens(ApplicationUser user)
        {
            var role = await _userManager.GetRolesAsync(user);
            List<string> permissions = new();

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

                new(ClaimTypes.NameIdentifier, user.Id),
                new(ClaimTypes.Name, user.UserName!),
            };

            foreach (var r in role)
            {
                var roleDetail = _roleManager.Roles.FirstOrDefault(x => x.Name == r);
                if (roleDetail.Name == "SuperAdmin")
                {
                    claims.Add(new(ClaimConstants.IsSuperAdmin, "Y"));
                    permissions.Add("Permissions.All");
                    continue;
                }
                claims.Add(new(ClaimConstants.IsSuperAdmin, "N"));
                var roleClaims = await _roleManager.GetClaimsAsync(roleDetail);
                permissions.AddRange(roleClaims.Select(x => x.Value));
            }

            var expires = DateTime.UtcNow.AddMinutes(
                Convert.ToDouble(jwtSettings["ExpiresInMinutes"]));
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds);

            var refreshToken = await GenerateRefreshToken(user);
            var model = new TokenResponseDTO
            {
                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = refreshToken,
                Expires = expires
            };
            return new ResponseModel<TokenResponseDTO>
            {
                Data = model,
                StatusCode = System.Net.HttpStatusCode.OK,
                Message = "Login SuccessFull"
            };

        }
        public async Task<bool> HasPermissionAsync(string userId, string permission)
        {
            //var permissions = await _cache.GetOrSetAsync(
            //    _cacheKeys.GetCacheKey(PMJClaims.Permission, userId),
            //    () => GetPermissionsAsync(userId, cancellationToken),
            //    cancellationToken: cancellationToken);
            var permissions = await GetPermissionsAsync(userId);
            return permissions?.Contains(permission) ?? false;
        }
        private async Task<List<string>> GetPermissionsAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            _ = user ?? throw new Exception("Authentication Failed.");

            var userRoles = await _userManager.GetRolesAsync(user);
            var permissions = new List<string>();
            foreach (var role in _roleManager.Roles
                .Where(r => userRoles.Contains(r.Name!))
                .ToList())
            {
                permissions.AddRange(_context.RoleClaims
                    .Where(rc => rc.RoleId == role.Id)
                    .Select(rc => rc.ClaimValue!)
                    .ToList());
            }

            return permissions.Distinct().ToList();
        }
    }
}
