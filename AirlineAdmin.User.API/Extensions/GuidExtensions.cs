namespace AirlineAdmin.User.API.Extensions;

public static class GuidExtensions
{
    extension (Guid guid)
    {
        /// <summary>
        /// Takes in a valid guid v7, and returns the datetime embedded in it.
        /// Technically, GUIDs aren't universal, but this seems to not be the case for GUIDs generated in the same application(?).
        /// </summary>
        /// <returns>A <see cref="DateTime">DateTime</see> object.</returns>
        public DateTime GetDateTimeFromV7()
        {
            string rawUnixTime = guid.ToString("N")[..12];
        
            var timeMilliSeconds = Convert.ToInt64(rawUnixTime,16);
        
            return DateTimeOffset.FromUnixTimeMilliseconds(timeMilliSeconds).DateTime;
        }
    }
}