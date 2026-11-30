using Microsoft.AspNetCore.Http;
using System.Security.Cryptography;
using System.Text;

namespace Application.Helper;

public static class IdGenerator
{
    public static string GenerateCachekeyFromRequest(HttpRequest request)
    {
        var url = $"{request.Scheme}://{request.Host}" +
                  $"{request.PathBase.ToUriComponent()}" +
                  $"{request.Path.ToUriComponent()}" +
                  $"{request.QueryString.ToUriComponent()}";

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(url));

        return $"http-cache:v1:{Convert.ToHexString(hash)}";
    }
}
