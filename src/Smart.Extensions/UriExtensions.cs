namespace Smart.Extensions;

public static class UriExtensions
{
    #region Is

    public static bool IsHttp(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == "http";
    }
    
    public static bool IsHttps(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == "https";
    }

    public static bool IsWeb(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
    }
    
    #endregion

    #region Has

    public static bool HasQuery(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));
        
        return uri.Query.Length > 0;
    }

    public static bool HasFragment(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));
        
        return uri.Fragment.Length > 0;
    }
    
    #endregion
}