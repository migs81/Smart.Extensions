namespace Smart.Extensions.IO;

public static class FileInfoExtensions
{
    #region Is

    /// <summary>
    /// Determines whether the specified file is empty.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <returns><see langword="true"/> if the file has a length of zero; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsEmpty(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Length == 0;
    }
    
    /// <summary>
    /// Determines whether the specified file is not empty.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <returns><see langword="true"/> if the file has a length greater than zero; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsNotEmpty(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Length != 0;
    }

    /// <summary>
    /// Determines whether the specified file is hidden.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <returns>
    /// <see langword="true"/> if the file has the <see cref="FileAttributes.Hidden"/> attribute
    /// set or its name starts with a period on Unix-based systems; otherwise, <see langword="false"/>.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsHidden(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        var isHiddenAttribute = (fileInfo.Attributes & FileAttributes.Hidden) != 0;
        
#if NET8_0_OR_GREATER
        var isUnixHidden = !OperatingSystem.IsWindows() && fileInfo.Name.StartsWith('.');
#else
        var isUnixHidden = Path.DirectorySeparatorChar == '/' && fileInfo.Name.StartsWith(".", StringComparison.Ordinal);
#endif

        return isHiddenAttribute || isUnixHidden;
    }
    
    /// <summary>
    /// Determines whether the specified file was created before the given date and time.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <param name="dateTime">The date and time to compare against.</param>
    /// <returns><see langword="true"/> if the file's creation time is earlier than the specified date and time; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsOlderThan(this FileInfo fileInfo, DateTime dateTime)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.CreationTime < dateTime;
    }
    
    /// <summary>
    /// Determines whether the specified file was created after the given date and time.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <param name="dateTime">The date and time to compare against.</param>
    /// <returns><see langword="true"/> if the file's creation time is later than the specified date and time; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool IsNewerThan(this FileInfo fileInfo, DateTime dateTime)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.CreationTime > dateTime;
    }
    
    #endregion

    #region Has

    /// <summary>
    /// Determines whether the specified file has the given extension.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <param name="extension">The file extension to compare against.</param>
    /// <returns><see langword="true"/> if the file has the specified extension; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool HasExtension(this FileInfo fileInfo, string extension)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Extension.Equals(extension, StringComparison.OrdinalIgnoreCase);
    } 
    
    /// <summary>
    /// Determines whether the specified file has the given file attributes.
    /// </summary>
    /// <param name="fileInfo">The file to check.</param>
    /// <param name="attributes">The file attributes to check for.</param>
    /// <returns><see langword="true"/> if the file has all specified attributes; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static bool HasAttribute(this FileInfo fileInfo, FileAttributes attributes)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Attributes.HasFlag(attributes);
    } 

    #endregion

    #region Get

    /// <summary>
    /// Gets the size of the specified file in bytes.
    /// </summary>
    /// <param name="fileInfo">The file whose size to retrieve.</param>
    /// <returns>The size of the file in bytes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static long GetSize(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return fileInfo.Length;
    }

    /// <summary>
    /// Gets the age of the specified file based on its creation time.
    /// </summary>
    /// <param name="fileInfo">The file whose age to retrieve.</param>
    /// <returns>A <see cref="TimeSpan"/> representing the time elapsed since the file was created.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static TimeSpan GetAge(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return DateTime.UtcNow - fileInfo.CreationTimeUtc;
    }

    /// <summary>
    /// Gets the name of the specified file without its extension.
    /// </summary>
    /// <param name="fileInfo">The file whose name to retrieve.</param>
    /// <returns>The file name without its extension.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static string GetFilenameWithoutExtension(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return Path.GetFileNameWithoutExtension(fileInfo.FullName);
    }
    
    #endregion

    #region Delete

    /// <summary>
    /// Deletes the specified file if it exists.
    /// </summary>
    /// <param name="fileInfo">The file to delete.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static void DeleteIfExists(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (fileInfo.Exists)
            fileInfo.Delete();
    }

    #endregion

    #region Create

    /// <summary>
    /// Creates the specified file if it does not already exist.
    /// </summary>
    /// <param name="fileInfo">The file to create.</param>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static void CreateIfNotExists(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (!fileInfo.Exists)
            fileInfo.Create();
    }

    #endregion

    #region Copy

    /// <summary>
    /// Copies the specified file to the given directory.
    /// </summary>
    /// <param name="fileInfo">The file to copy.</param>
    /// <param name="directoryInfo">The destination directory.</param>
    /// <returns>A <see cref="FileInfo"/> representing the copied file.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="fileInfo"/> or <paramref name="directoryInfo"/> is <see langword="null"/>.
    /// </exception>
    public static FileInfo CopyToDirectory(this FileInfo fileInfo, DirectoryInfo directoryInfo)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = directoryInfo ?? throw new ArgumentNullException(nameof(directoryInfo));
        
        return fileInfo.CopyTo(Path.Combine(directoryInfo.FullName, fileInfo.Name));
    }

    #endregion

    #region Move

    /// <summary>
    /// Moves the specified file to the given directory.
    /// </summary>
    /// <param name="fileInfo">The file to move.</param>
    /// <param name="directoryInfo">The destination directory.</param>
    /// <returns>A <see cref="FileInfo"/> representing the moved file.</returns>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="fileInfo"/> or <paramref name="directoryInfo"/> is <see langword="null"/>.
    /// </exception>
    public static FileInfo MoveToDirectory(this FileInfo fileInfo, DirectoryInfo directoryInfo)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = directoryInfo ?? throw new ArgumentNullException(nameof(directoryInfo));

        fileInfo.MoveTo(Path.Combine(directoryInfo.FullName, fileInfo.Name));
        return fileInfo;
    }

    #endregion

    #region Set

    /// <summary>
    /// Sets or removes the read-only attribute of the specified file.
    /// </summary>
    /// <param name="fileInfo">The file to modify.</param>
    /// <param name="isReadOnly">
    /// <see langword="true"/> to set the read-only attribute; otherwise, <see langword="false"/> to remove it.
    /// </param>
    /// <returns>The modified <see cref="FileInfo"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static FileInfo SetReadOnly(this FileInfo fileInfo, bool isReadOnly)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (isReadOnly)
            fileInfo.Attributes |= FileAttributes.ReadOnly;
        else
            fileInfo.Attributes &= ~FileAttributes.ReadOnly;
        
        return fileInfo;
    }

    #endregion

    #region Read

    /// <summary>
    /// Reads all text from the specified file.
    /// </summary>
    /// <param name="fileInfo">The file to read.</param>
    /// <returns>The contents of the file as a string.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static string ReadAllText(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return File.ReadAllText(fileInfo.FullName);
    }

    /// <summary>
    /// Reads all bytes from the specified file.
    /// </summary>
    /// <param name="fileInfo">The file to read.</param>
    /// <returns>A byte array containing the contents of the file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    public static byte[] ReadAllBytes(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return File.ReadAllBytes(fileInfo.FullName);
    }
    
    #endregion
    
    #region Write
    
    /// <summary>
    /// Writes the specified text to the file, creating the file if it does not exist.
    /// </summary>
    /// <param name="fileInfo">The file to write to.</param>
    /// <param name="text">The text to write.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="fileInfo"/> or <paramref name="text"/> is <see langword="null"/>.
    /// </exception>
    public static void WriteAllText(this FileInfo fileInfo, string text)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        
        File.WriteAllText(fileInfo.FullName, text);
    }
    
    /// <summary>
    /// Writes the specified byte array to the file, creating the file if it does not exist.
    /// </summary>
    /// <param name="fileInfo">The file to write to.</param>
    /// <param name="bytes">The byte array to write.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="fileInfo"/> or <paramref name="bytes"/> is <see langword="null"/>.
    /// </exception>
    public static void WriteAllBytes(this FileInfo fileInfo, byte[] bytes)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = bytes ?? throw new ArgumentNullException(nameof(bytes));
        
        File.WriteAllBytes(fileInfo.FullName, bytes);
    }
    
    #endregion

    #region Append

    /// <summary>
    /// Appends the specified text to the end of the file, creating the file if it does not exist.
    /// </summary>
    /// <param name="fileInfo">The file to append text to.</param>
    /// <param name="text">The text to append.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="fileInfo"/> or <paramref name="text"/> is <see langword="null"/>.
    /// </exception>
    public static void AppendAllText(this FileInfo fileInfo, string text)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        
        File.AppendAllText(fileInfo.FullName, text);
    }

    #endregion

    #region Rename

    /// <summary>
    /// Renames the specified file.
    /// </summary>
    /// <param name="fileInfo">The file to rename.</param>
    /// <param name="newName">The new name of the file, including its extension if applicable.</param>
    /// <returns>A <see cref="FileInfo"/> representing the renamed file.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="fileInfo"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="newName"/> is <see langword="null"/>, empty, or consists only of whitespace characters.</exception>
    public static FileInfo Rename(this FileInfo fileInfo, string newName)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("The file name cannot be null or whitespace.", nameof(newName));

        var newPath = Path.Combine(fileInfo.DirectoryName!, newName);
        fileInfo.MoveTo(newPath);

        return fileInfo;
    }

    #endregion
}