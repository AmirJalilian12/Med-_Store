namespace Application.Common.Mapping.Resolvers
{
    public static class ProductImageUrlResolver
    {
        public static string? Resolve(string? imageName, string baseUrl, string imagesPath)
        {
            if (string.IsNullOrWhiteSpace(imageName))
                return null;

            var value = imageName.Trim();

            // آدرس کامل HTTP یا HTTPS را تغییر نده.
            if (Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            {
                return value;
            }

            var path = value.TrimStart('/');
            var folder = imagesPath.Trim().Trim('/');

            // فقط وقتی پوشه در مسیر نیست، آن را اضافه کن.
            if (folder.Length > 0 &&
                !path.StartsWith(folder + "/", StringComparison.Ordinal))
            {
                path = $"{folder}/{path}";
            }

            return $"{baseUrl.TrimEnd('/')}/{path}";
        }

    }
}