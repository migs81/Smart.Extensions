namespace Smart.Extensions;

/// <summary>
/// Contains extension methods for Guids
/// </summary>
public static class GuidExtensions
{
    /// <summary>
    /// Determines whether the specified GUID is empty.
    /// </summary>
    /// <param name="value">The GUID to check.</param>
    /// <returns><see langword="true"/> if the GUID is equal to <see cref="Guid.Empty"/>; otherwise, <see langword="false"/>.</returns>
    public static bool IsEmpty(this Guid value) => value == Guid.Empty;
    
    /// <summary>
    /// Determines whether the specified GUID is not empty.
    /// </summary>
    /// <param name="value">The GUID to check.</param>
    /// <returns><see langword="true"/> if the GUID is not equal to <see cref="Guid.Empty"/>; otherwise, <see langword="false"/>.</returns>
    public static bool IsNotEmpty(this Guid value)  => value != Guid.Empty;
    
    /// <summary>
    /// Converts the specified GUID to its 32-character hexadecimal representation without hyphens.
    /// </summary>
    /// <param name="value">The GUID to convert.</param>
    /// <returns>A 32-character hexadecimal string representing the GUID.</returns>
    public static string ToShortString(this Guid value) => value.ToString("N");
}