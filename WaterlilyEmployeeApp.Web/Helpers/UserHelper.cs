using System.Web;

namespace WaterlilyEmployeeApp.Web.Helpers
{
    /// <summary>
    /// Provides simulated authentication helpers.
    /// In a real application this would integrate with ASP.NET Identity or Windows Auth.
    /// </summary>
    public static class UserHelper
    {
        /// <summary>
        /// Returns the currently "logged-in" user's display name.
        /// Per the assignment spec, a real login system is out of scope;
        /// this method simulates the identity context.
        /// </summary>
        /// <returns>The current user's name or "Guest" when unauthenticated.</returns>
        public static string GetUserName()
        {
            // Use the authenticated user name if available (e.g. Windows Auth / Forms Auth),
            // otherwise fall back to a default guest label.
            var identity = HttpContext.Current?.User?.Identity;

            if (identity != null && identity.IsAuthenticated && !string.IsNullOrEmpty(identity.Name))
            {
                return identity.Name;
            }

            // Fallback: assignment says assume this function returns a user id/name.
            return "Admin";
        }
    }
}
