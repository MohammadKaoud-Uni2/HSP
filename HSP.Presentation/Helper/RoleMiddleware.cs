namespace HSP.Presentation.Helper
{
    public class RoleMiddleware
    {

        private readonly RequestDelegate _next;

        public RoleMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User;

         
            if (user.Identity?.IsAuthenticated == true)
            {
                var path = context.Request.Path.Value.ToLower();

                if (path == "/" || path == "/home" || path == "/home/index")
                {
                    if (user.IsInRole("Customer"))
                    {
                        context.Response.Redirect("/Customer/index");
                        return;
                    }

                    if (user.IsInRole("ServiceProvider"))
                    {
                        context.Response.Redirect("/Request/list");
                        return;
                    }
                    if (user.IsInRole("Admin"))
                    {
                        context.Response.Redirect("/Admin/Dashboard");
                        return;
                    }
                }
            }

            await _next(context);
        }
    }

}

