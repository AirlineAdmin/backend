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
                Expires = DateTimeOffset.Now.AddDays(3), // TODO, make this configurable through the env file
                Secure = true,
                Domain = Environment.GetEnvironmentVariable("ROOT_DOMAIN"),
                SameSite = SameSiteMode.Strict
            });
        }
        
        /// <summary>
        /// Sets the access token cookie with the designated value.
        /// </summary>
        /// <param name="cookieValue">The value to set the access token to</param>
        public void SetAccessTokenCookie(string cookieValue)
        {
            context.Response.Cookies.Append("AirlineAdminAccessToken",cookieValue,new CookieOptions
            {
                HttpOnly = true,
                Expires = DateTimeOffset.Now.AddMinutes(15),
                Secure = true,
                Domain = Environment.GetEnvironmentVariable("ROOT_DOMAIN"),
                SameSite = SameSiteMode.Strict
            });
        }
    }
}