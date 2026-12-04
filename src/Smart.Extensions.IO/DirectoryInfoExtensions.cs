namespace Smart.Extensions.IO;

public static class DirectoryInfoExtensions
{
    #region Is

    /// <summary>
    /// Determines whether the specified directory is empty.
    /// </summary>
    /// <param name="directoryInfo">The directory to check.</param>
    /// <returns><see langword="true"/> if the directory contains no files or subdirectories; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static bool IsEmpty(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));
        
        return directoryInfo.GetFiles().Length == 0 && 
               directoryInfo.GetDirectories().Length == 0;
    }
    
    /// <summary>
    /// Determines whether the specified directory is a root directory.
    /// </summary>
    /// <param name="directoryInfo">The directory to check.</param>
    /// <returns><see langword="true"/> if the directory has no parent directory; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static bool IsRoot(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        return directoryInfo.Parent is null;
    }

    #endregion
    
    #region Has
    
    /// <summary>
    /// Determines whether the specified directory contains any files.
    /// </summary>
    /// <param name="directoryInfo">The directory to check.</param>
    /// <returns><see langword="true"/> if the directory contains at least one file; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static bool HasFiles(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));
        
        return directoryInfo.GetFiles().Length > 0;
    }
    
    /// <summary>
    /// Determines whether the specified directory contains any subdirectories.
    /// </summary>
    /// <param name="directoryInfo">The directory to check.</param>
    /// <returns><see langword="true"/> if the directory contains at least one subdirectory; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static bool HasDirectories(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));
        
        return directoryInfo.GetDirectories().Length > 0;
    }

    #endregion

    #region Get

    /// <summary>
    /// Gets the number of files in the specified directory, excluding subdirectories.
    /// </summary>
    /// <param name="directoryInfo">The directory to count the files in.</param>
    /// <returns>The number of files in the directory.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static int GetFileCount(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        return directoryInfo.GetFiles().Length;
    }
    
    /// <summary>
    /// Gets the total number of files in the specified directory and all its subdirectories.
    /// </summary>
    /// <param name="directoryInfo">The directory to count the files in.</param>
    /// <returns>The total number of files in the directory and all its subdirectories.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static int GetFileCountRecursive(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        return directoryInfo.GetFiles("*", SearchOption.AllDirectories).Length;
    }
    
    /// <summary>
    /// Gets the number of immediate subdirectories in the specified directory.
    /// </summary>
    /// <param name="directoryInfo">The directory to count the subdirectories in.</param>
    /// <returns>The number of immediate subdirectories in the directory.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static int GetDirectoryCount(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        return directoryInfo.GetDirectories().Length;
    }

    /// <summary>
    /// Gets the total number of subdirectories in the specified directory and all its subdirectories.
    /// </summary>
    /// <param name="directoryInfo">The directory to count the subdirectories in.</param>
    /// <returns>The total number of subdirectories in the directory and all its subdirectories.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    public static int GetDirectoryCountRecursive(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        return directoryInfo.GetDirectories("*", SearchOption.AllDirectories).Length;
    }

    #endregion

    #region Create

    /// <summary>
    /// Creates the specified directory if it does not already exist.
    /// </summary>
    /// <param name="directoryInfo">The directory to create.</param>
    /// <returns>The specified <see cref="DirectoryInfo"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    /// <exception cref="IOException">The directory could not be created.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission to create the directory.</exception>
    public static DirectoryInfo CreateIfNotExists(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        if (!directoryInfo.Exists)
            directoryInfo.Create();

        return directoryInfo;
    }

    #endregion

    #region Clear

    /// <summary>
    /// Removes all files and subdirectories from the specified directory.
    /// </summary>
    /// <param name="directoryInfo">The directory to clear.</param>
    /// <returns>The specified <see cref="DirectoryInfo"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="directoryInfo"/> is <see langword="null"/>.</exception>
    /// <exception cref="IOException">A file or subdirectory could not be deleted.</exception>
    /// <exception cref="UnauthorizedAccessException">The caller does not have the required permission to delete files or subdirectories.</exception>
    public static DirectoryInfo Clear(this DirectoryInfo directoryInfo)
    {
        if (directoryInfo is null)
            throw new ArgumentNullException(nameof(directoryInfo));

        foreach (var file in directoryInfo.GetFiles())
            file.Delete();

        foreach (var directory in directoryInfo.GetDirectories())
            directory.Delete(true);

        return directoryInfo;
    }

    #endregion
}