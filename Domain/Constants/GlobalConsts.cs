namespace MadrasatyBackend.Domain.Constants;

public static class GlobalConsts
{
    public const string TestUserName   = "test@local";
    public const string AdminUserName  = "Admin";
    public const string DummyPassword  = "Administrator1!";
    public const string AdminEmail     = "administrator@localhost";

    public const string AdminFirstName = "Admin";
    public const string AdminLastName  = "User";

    public const string AdminRoleName  = "Administrateur";
    public const string UserRoleName   = "Utilisateur";

    public static readonly int PageSize = 10;


    public static readonly string[] BackendPaths      = { "/api/", "/_configuration/", "/.well-known/", "/authentication/", "/connect/", "/Identity/" };
    public static readonly string[] FrontendAssetsExt = { "png", "gif", "ico", "css", "js", "svg", "ttf", "woff", "woff2", "eot" };

    // 1 week
    public const int CacheDuration     = 60 * 60 * 24 * 7;
}