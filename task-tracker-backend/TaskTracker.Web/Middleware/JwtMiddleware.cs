    using TaskTracker.Core.IServices;

    namespace TaskTracker.Web.Middleware;

    //TODO у тебя уже есть встроенная мидлвара в Microsoft.AspNetCore.Authentication.JwtBearer
    //TODO просто юзани ее и настрой
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, IJwtService jwtService, ILogger<JwtMiddleware> logger)
        {
            if (context.Request.Method == "OPTIONS")
            {
                await _next(context);
                return;
            }

            var authHeader = context.Request.Headers["Authorization"].FirstOrDefault();
    
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                var token = authHeader.Substring("Bearer ".Length).Trim();
        
                if (!string.IsNullOrEmpty(token))
                {
                    try
                    {
                        var userId = jwtService.ValidateToken(token);
                
                        if (userId != null)
                        {
                            context.Items["UserId"] = userId;
                        }
                    }
                    catch (Exception ex)
                    {
                        logger.LogError(ex, "Error validating token");
                    }
                }
            }

            await _next(context);
        }
    }