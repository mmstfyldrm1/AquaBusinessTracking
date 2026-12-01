using Hangfire.Dashboard;

namespace AquaBusinessTrackingWebApi.Services
{
    public class HangfireAdminFilter : IDashboardAuthorizationFilter
    {
        private readonly string[] _allowedIps;

        public HangfireAdminFilter(string[] allowedIps)
        {
            _allowedIps = allowedIps;
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();
            var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString();

            if (remoteIp == null)
                return false;

            // Sunucunun kendisi (localhost)
            if (remoteIp == "::1" || remoteIp == "127.0.0.1")
                return true;

            return _allowedIps.Contains(remoteIp);
        }
    }
}