namespace AirlineAdmin.User.API.Extensions;

public static class HttpContextExtensions
{
    extension(HttpContext context)
    {
        /// <summary>
        /// Sets the refresh token cookie with the designated value.
        /// Doing it as an extension allows us to easily eliminate a bit of boilerplate.
        /// </summary>
        /// <param name="cookieValue">The value to set the refresh token to</param>
        public void SetRefreshTokenCookie(string cookieValue)
        {
            context.Response.Cookies.Append("AirlineAdminRefresh",cookieValue,new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.Now.AddDays(3),
                Secure = true,
                Domain = Environment.GetEnvironmentVariable("ROOT_DOMAIN"),
                SameSite = SameSiteMode.Strict
            });
        }
    }
}