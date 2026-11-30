namespace Smart.Extensions;

/// <summary>
/// Contains extension methods for booleans
/// </summary>
public static class BooleanExtensions
{
    /// <summary>
    /// Converts the specified Boolean value to its integer representation (1 or 0).
    /// </summary>
    /// <param name="value">The Boolean value to convert.</param>
    /// <returns>1 if <paramref name="value"/> is <see langword="true"/>; otherwise, 0.</returns>
    public static int ToInt(this bool value) => value ? 1 : 0;
    
    /// <summary>
    /// Converts the specified Boolean value to its textual representation ("Yes" or "No").
    /// </summary>
    /// <param name="value">The Boolean value to convert.</param>
    /// <returns>"Yes" if <paramref name="value"/> is <see langword="true"/>; otherwise, "No".</returns>
    public static string ToYesNo(this bool value) => value ? "Yes" : "No";
    
    /// <summary>
    /// Converts the specified Boolean value to one of two strings.
    /// </summary>
    /// <param name="value">The Boolean value to convert.</param>
    /// <param name="ifTrue">The string to return if <paramref name="value"/> is <see langword="true"/>.</param>
    /// <param name="ifFalse">The string to return if <paramref name="value"/> is <see langword="false"/>.</param>
    /// <returns><paramref name="ifTrue"/> if <paramref name="value"/> is <see langword="true"/>; otherwise, <paramref name="ifFalse"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="ifTrue"/> or <paramref name="ifFalse"/> is <see langword="null"/>.</exception>
    public static string ToString(this bool value, string ifTrue, string ifFalse)
    {
        if (ifTrue is null) 
            throw new ArgumentNullException(nameof(ifTrue));
        
        if (ifFalse is null) 
            throw new ArgumentNullException(nameof(ifFalse));
        
        return value ? ifTrue : ifFalse;
    }
}