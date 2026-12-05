namespace Smart.Extensions;

public static class UriExtensions
{
    #region Is

    /// <summary>
    /// Determines whether the specified URI uses the HTTP scheme.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><see langword="true"/> if the URI uses the HTTP scheme; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
    public static bool IsHttp(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == "http";
    }
    
    /// <summary>
    /// Determines whether the specified URI uses the HTTPS scheme.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><see langword="true"/> if the URI uses the HTTPS scheme; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
    public static bool IsHttps(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == "https";
    }

    /// <summary>
    /// Determines whether the specified URI uses the HTTP or HTTPS scheme.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><see langword="true"/> if the URI uses HTTP or HTTPS; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
    public static bool IsWeb(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));

        return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
    }
    
    #endregion

    #region Has

    /// <summary>
    /// Determines whether the specified URI contains a query component.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><see langword="true"/> if the URI contains a query component; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
    public static bool HasQuery(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));
        
        return uri.Query.Length > 0;
    }

    /// <summary>
    /// Determines whether the specified URI contains a fragment component.
    /// </summary>
    /// <param name="uri">The URI to check.</param>
    /// <returns><see langword="true"/> if the URI contains a fragment component; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="uri"/> is <see langword="null"/>.</exception>
    public static bool HasFragment(this Uri uri)
    {
        if (uri is null)
            throw new ArgumentNullException(nameof(uri));
        
        return uri.Fragment.Length > 0;
    }
    
    #endregion
}