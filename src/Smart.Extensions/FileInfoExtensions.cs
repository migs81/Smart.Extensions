namespace Smart.Extensions;

public static class FileInfoExtensions
{
    #region Is

    public static bool IsEmpty(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Length == 0;
    }
    
    public static bool IsNotEmpty(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Length != 0;
    }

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
    
    
    public static bool IsOlderThan(this FileInfo fileInfo, DateTime dateTime)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.CreationTime < dateTime;
    }
    
    public static bool IsNewerThan(this FileInfo fileInfo, DateTime dateTime)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.CreationTime > dateTime;
    }
    
    #endregion

    #region Has

    public static bool HasExtension(this FileInfo fileInfo, string extension)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Extension.Equals(extension, StringComparison.OrdinalIgnoreCase);
    } 
    
    public static bool HasAttribute(this FileInfo fileInfo, FileAttributes attributes)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return fileInfo.Attributes.HasFlag(attributes);
    } 

    #endregion

    #region Get

    public static long GetSize(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return fileInfo.Length;
    }

    public static TimeSpan GetAge(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return DateTime.Now - fileInfo.CreationTime;
    }

    public static string GetFilenameWithoutExtension(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        return Path.GetFileNameWithoutExtension(fileInfo.FullName);
    }
    
    #endregion

    #region Delete

    public static void DeleteIfNotExists(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (fileInfo.Exists)
            fileInfo.Delete();
    }

    #endregion

    #region Create

    public static void CreateIfNotExists(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (fileInfo.Exists)
            fileInfo.Create();
    }

    #endregion

    #region Copy

    public static FileInfo CopyToDirectory(this FileInfo fileInfo, DirectoryInfo directoryInfo)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = directoryInfo ?? throw new ArgumentNullException(nameof(directoryInfo));
        
        return fileInfo.CopyTo(Path.Combine(directoryInfo.FullName, fileInfo.Name));
    }

    #endregion

    #region Move

    public static FileInfo MoveToDirectory(this FileInfo fileInfo, DirectoryInfo directoryInfo)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = directoryInfo ?? throw new ArgumentNullException(nameof(directoryInfo));

        fileInfo.MoveTo(Path.Combine(directoryInfo.FullName, fileInfo.Name));
        return fileInfo;
    }

    #endregion

    #region Set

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

    public static FileInfo SetHidden(this FileInfo fileInfo, bool isHidden)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));

        if (isHidden)
            fileInfo.Attributes |= FileAttributes.Hidden;
        else
            fileInfo.Attributes &= ~FileAttributes.Hidden;

        return fileInfo;
    }
    
    #endregion

    #region Read

    public static string ReadAllText(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return File.ReadAllText(fileInfo.FullName);
    }

    public static byte[] ReadAllBytes(this FileInfo fileInfo)
    {
        if (fileInfo is null)
            throw new ArgumentNullException(nameof(fileInfo));
        
        return File.ReadAllBytes(fileInfo.FullName);
    }
    
    #endregion
    
    #region Write
    
    public static void WriteAllText(this FileInfo fileInfo, string text)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        
        File.WriteAllText(fileInfo.FullName, text);
    }
    
    public static void WriteAllBytes(this FileInfo fileInfo, byte[] bytes)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = bytes ?? throw new ArgumentNullException(nameof(bytes));
        
        File.WriteAllBytes(fileInfo.FullName, bytes);
    }
    
    #endregion

    #region Append

    public static void AppendAllText(this FileInfo fileInfo, string text)
    {
        _ = fileInfo ?? throw new ArgumentNullException(nameof(fileInfo));
        _ = text ?? throw new ArgumentNullException(nameof(text));
        
        File.AppendAllText(fileInfo.FullName, text);
    }

    #endregion

    #region Rename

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