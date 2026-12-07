namespace Stackd.Models
{
    /// <summary>
    /// Author: ASP.NET Core MVC template (kept unchanged)
    /// Data for the error page.
    /// </summary>
    public class ErrorViewModel
    {
        /// <summary>
        /// The id of the request that failed, for tracing.
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// Whether there is a request id to show.
        /// </summary>
        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
