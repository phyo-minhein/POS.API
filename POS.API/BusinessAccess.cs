using System.Security.Claims;

namespace POS.API;

public static class BusinessAccess
{
    public const string Policy = "BusinessMember";
    public const string Claim = "business_id";
    public const string Admin = "Admin";
    public const string Cashier = "Cashier";

    public static int GetBusinessId(ClaimsPrincipal? user) =>
        user?.Identity?.IsAuthenticated == true &&
        int.TryParse(user.FindFirstValue(Claim), out var id) && id > 0 ? id : 0;
}
