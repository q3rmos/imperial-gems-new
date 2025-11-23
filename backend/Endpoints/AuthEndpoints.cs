using ImperialGems.Api.Auth;
using ImperialGems.Api.Data;
using ImperialGems.Api.Domain;
using ImperialGems.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImperialGems.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
        {
            var g = app.MapGroup("/api/auth");

            g.MapPost("/register", async ([FromBody] RegisterRequest req, AppDb db) =>
            {
                if (string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrWhiteSpace(req.Password))
                    return Results.BadRequest(new { error = "Login/password are empty" });

                if (req.Password.Length < 8 || !req.Password.Any(char.IsDigit))
                {
                    return Results.BadRequest(new { error = "The password is too weak. It must be at least 8 characters long and contain at least one number." });
                }

                if (await db.Users.AnyAsync(u => u.Login == req.Login))
                    return Results.Conflict(new { error = "Login is taken" });

                db.Users.Add(new AppUser { Login = req.Login.Trim(), PasswordHash = PasswordHasher.Hash(req.Password) });
                await db.SaveChangesAsync();
                return Results.Created($"/api/users/{req.Login}", new { message = "OK" });
            });

            g.MapPost("/login", async (
                LoginRequest req,
                AppDb db,
                JwtOptions jwtOpts,
                LoginRateLimiter limiter,
                HttpContext ctx) =>
            {
                var ip = ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown";

                if (limiter.IsBlocked(ip))
                {
                    return Results.StatusCode(StatusCodes.Status429TooManyRequests);
                }

                if (string.IsNullOrWhiteSpace(req.Login) || string.IsNullOrWhiteSpace(req.Password))
                {
                    limiter.RegisterFail(ip);
                    return Results.BadRequest(new { error = "Invalid username or password" });
                }

                var user = await db.Users.FirstOrDefaultAsync(u => u.Login == req.Login);
                if (user == null)
                {
                    limiter.RegisterFail(ip);
                    return Results.BadRequest(new { error = "Invalid username or password" });
                }

                if (!PasswordHasher.Verify(req.Password, user.PasswordHash))
                {
                    limiter.RegisterFail(ip);
                    return Results.BadRequest(new { error = "Invalid username or password" });
                }

                limiter.Clear(ip);

                var token = JwtIssuer.Issue(user.Id, user.Login, jwtOpts, user.Role);

                return Results.Ok(new
                {
                    token,
                    role = user.Role,
                    expires = DateTime.UtcNow.AddHours(12)
                });
            });

            return app;
        }
    }
}