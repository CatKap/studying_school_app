namespace SchoolApp.Middleware
{
    public class AuthenticationMiddleware
    {
        private readonly RequestDelegate _next;

        public AuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sessionId = context.Session.GetString("SessionId");
            var cookieSessionId = context.Request.Cookies["AuthSession"];

            // Проверяем, авторизован ли пользователь
            if (string.IsNullOrEmpty(sessionId) || sessionId != cookieSessionId)
            {
                // Если не авторизован и пытается получить доступ не к странице логина
                if (!context.Request.Path.StartsWithSegments("/Login") &&
                    !context.Request.Path.StartsWithSegments("/_") &&
                    !context.Request.Path.StartsWithSegments("/css") &&
                    !context.Request.Path.StartsWithSegments("/js"))
                {
                    context.Response.Redirect("/Login");
                    return;
                }
            }

            await _next(context);
        }
    }
}
