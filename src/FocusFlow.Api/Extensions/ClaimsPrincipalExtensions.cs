using System.Security.Claims;

namespace FocusFlow.Api.Extensions {
    public static class ClaimsPrincipalExtensions {
        public static long GetUserId(this ClaimsPrincipal principal) {
            var value = principal.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!long.TryParse(value, out var userId)) {
                throw new InvalidOperationException(
                    "The authenticated user ID is missing from the token.");
            }

            return userId;
        }
    }
}
