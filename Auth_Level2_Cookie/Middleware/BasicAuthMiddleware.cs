using System.Text;
using Auth_Level2_Cookie.Data;
using Microsoft.EntityFrameworkCore;

namespace Auth_Level2_Cookie.Middleware
{
    public class BasicAuthMiddleware
    {
        private readonly RequestDelegate _next;

        public BasicAuthMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, AppDbContext db)
        {
            // Check for Authorization header
            if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Missing Authorization header");
                return;
            }

            if (string.IsNullOrWhiteSpace(authHeader))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Empty Authorization header");
                return;
            }

            try
            {
                // Expecting "Basic base64string"
                var parts = authHeader.ToString().Split(' ');
                if (parts.Length != 2 || parts[0] != "Basic")
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Authorization header format");
                    return;
                }

                var base64Credentials = parts[1];
                var credentialBytes = Convert.FromBase64String(base64Credentials);
                var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':');

                if (credentials.Length != 2)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid Authorization header value");
                    return;
                }

                var username = credentials[0];
                var password = credentials[1];

                // Check against SQLite Users table
                var user = await db.Users.FirstOrDefaultAsync(u =>
                    u.Username == username && u.Password == password);

                if (user == null)
                {
                    context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("Invalid username or password");
                    return;
                }

                // Optionally, attach user info to HttpContext for later use
                context.Items["User"] = user;

                // Call the next middleware
                await _next(context);
            }
            catch
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid Authorization header encoding");
            }
        }
    }
}
