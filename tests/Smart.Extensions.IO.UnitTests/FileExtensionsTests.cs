using System.Runtime.InteropServices;
using JetBrains.Annotations;

namespace Smart.Extensions.IO.UnitTests;

[TestSubject(typeof(FileInfoExtensions))]
public class FileExtensionsTests
{
    private static DirectoryInfo CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        return Directory.CreateDirectory(path);
    }

    private static FileInfo CreateTemporaryFile(DirectoryInfo directory, string text,
        FileAttributes attributes = FileAttributes.None)
    {
        // filename
        var filename = $"{Guid.NewGuid()}.txt";
        
        // hidden? solution for Linux/MacOS
        if (attributes == FileAttributes.Hidden && (OperatingSystem.IsLinux() || OperatingSystem.IsMacOS()))
            filename = $".{filename}";
        
        // write file
        var path = Path.Combine(directory.FullName, filename);
        File.WriteAllText(path, text);

        // get file info
        var file = new FileInfo(path) { Attributes = attributes };
        
        return file;
    }
    
    #region IsEmpty

    [Fact]
    public void IsEmpty_WhenFileIsEmpty_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.IsEmpty();
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void IsEmpty_WhenFileIsNotEmpty_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        
        try
        {
            // act
            var result = file.IsEmpty();
            
            // assert
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void IsEmpty_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.IsEmpty());
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsNotEmpty

    [Fact]
    public void IsNotEmpty_WhenFileIsNotEmpty_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        
        try
        {
            // act
            var result = file.IsNotEmpty();
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void IsNotEmpty_WhenFileIsEmpty_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.IsNotEmpty();
            
            // assert
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void IsNotEmpty_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.IsNotEmpty());
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsHidden

    [Fact]
    public void IsHidden_WhenFileIsHidden_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "", FileAttributes.Hidden);
        
        try
        {
            // act
            var result = file.IsHidden();
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void IsHidden_WhenFileIsNotHidden_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.IsHidden();
            
            // assert
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void IsHidden_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.IsHidden());
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsOlderThan

    [Fact]
    public void IsOlderThan_WhenFileIsOlder_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "", FileAttributes.Archive);
        var dateTime = DateTime.Now.AddDays(1);
        
        try
        {
            // act
            var result = file.IsOlderThan(dateTime);
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void IsOlderThan_WhenFileIsNotOlder_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        var dateTime = DateTime.Now.AddDays(-1);
        
        try
        {
            // act
            var result = file.IsOlderThan(dateTime);
            
            // assert
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void IsOlderThan_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.IsOlderThan(DateTime.Now));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsNewerThan

    [Fact]
    public void IsNewerThan_WhenFileIsNewer_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "", FileAttributes.Archive);
        var dateTime = DateTime.Now.AddDays(-1);
        
        try
        {
            // act
            var result = file.IsNewerThan(dateTime);
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void IsNewerThan_WhenFileIsNotNewer_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        var dateTime = DateTime.Now.AddDays(1);
        
        try
        {
            // act
            var result = file.IsNewerThan(dateTime);
            
            // assert
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void IsNewerThan_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.IsNewerThan(DateTime.Now));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion

    #region HasExtension

    [Fact]
    public void HasExtension_WhenFileHasExpectedExtension_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.HasExtension(".txt");
            
            // assert
            Assert.Equal(".txt", file.Extension);
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void HasExtension_WhenFileHasNotExpectedExtension_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.HasExtension(".jpg");
            
            // assert
            Assert.Equal(".txt", file.Extension);
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void HasExtension_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.HasExtension(".txt"));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region HasAttribute

    [Fact]
    public void HasAttribute_WhenFileHasExpectedAttribute_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.HasAttribute(FileAttributes.Normal);
            
            // assert
            Assert.True(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void HasAttribute_WhenFileHasNotExpectedAttribute_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.HasAttribute(FileAttributes.Hidden);
            
            // assert
            Assert.Equal(".txt", file.Extension);
            Assert.False(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void HasAttribute_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.HasAttribute(FileAttributes.Normal));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetSize

    [Fact]
    public void GetSize_WhenCalled_ShouldReturnSize()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.GetSize();
            
            // assert
            Assert.Equal(0L, result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void GetSize_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.GetSize());
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetAge

    [Fact]
    public void GetAge_WhenCalled_ShouldReturnAge()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            var result = file.GetAge();
            
            // assert
            Assert.True(result.Ticks > 0);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void GetAge_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.GetAge());
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetFilenameWithoutExtension

    [Fact]
    public void GetFilenameWithoutExtension_WhenCalled_ShouldReturnFilename()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        var expected = Path.GetFileNameWithoutExtension(file.FullName);
        
        try
        {
            // act
            var result = file.GetFilenameWithoutExtension();
            
            // assert
            Assert.Equal(expected, result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void GetFilenameWithoutExtension_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(file.GetFilenameWithoutExtension);
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region DeleteIfExists

    [Fact]
    public void DeleteIfExists_WhenFileExists_ShouldDeleteFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            file.DeleteIfExists();
            
            // assert
            Assert.False(file.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void DeleteIfExists_WhenFileNotExists_ShouldDoNothing()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = new FileInfo(Path.Combine(directory.FullName, Path.GetRandomFileName()));
        
        try
        {
            // act
            file.DeleteIfExists();
            
            // assert
            Assert.False(file.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void DeleteIfExists_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(file.DeleteIfExists);
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion

    #region CreateIfNotExists

    [Fact]
    public void CreateIfNotExists_WhenFileNotExists_ShouldCreateFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = new FileInfo(Path.Combine(directory.FullName, Path.GetRandomFileName()));
        
        try
        {
            // act
            file.CreateIfNotExists();
            
            // assert
            Assert.True(file.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void CreateIfNotExists_WhenFileExists_ShouldDoNothing()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            file.CreateIfNotExists();
            
            // assert
            Assert.True(file.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void CreateIfNotExists_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(file.CreateIfNotExists);
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region CopyToDirectory

    [Fact]
    public void CopyToDirectory_WhenCalled_ShouldCopyFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        var directory2 = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = file.CopyToDirectory(directory2);
            
            // assert
            Assert.Equal(directory2.FullName, result.Directory?.FullName);
            Assert.True(file.Exists);
            Assert.True(result.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void CopyToDirectory_WhenFileInfoIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        
        // act
        var result = Record.Exception(() => file.CopyToDirectory(directory));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Fact]
    public void CopyToDirectory_WhenDirectoryInfoIsNull_ShouldThrow()
    {
        // arrange
        var file = new FileInfo(Path.Combine(Directory.GetCurrentDirectory(), Path.GetRandomFileName()));
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => file.CopyToDirectory(directory));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region MoveToDirectory

    [Fact]
    public void MoveToDirectory_WhenCalled_ShouldMoveFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        var directory2 = CreateTemporaryDirectory();
        var originalPath = file.FullName;
        
        try
        {
            // act
            var result = file.MoveToDirectory(directory2);
            
            // assert
            Assert.Equal(directory2.FullName, result.Directory?.FullName);
            Assert.False(File.Exists(originalPath)); // original file should not exist anymore
            Assert.True(result.Exists);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void MoveToDirectory_WhenFileInfoIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        var directory = new DirectoryInfo(Directory.GetCurrentDirectory());
        
        // act
        var result = Record.Exception(() => file.MoveToDirectory(directory));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Fact]
    public void MoveToDirectory_WhenDirectoryInfoIsNull_ShouldThrow()
    {
        // arrange
        var file = new FileInfo(Path.Combine(Directory.GetCurrentDirectory(), Path.GetRandomFileName()));
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => file.MoveToDirectory(directory));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region SetReadOnly

    [Fact]
    public void SetReadOnly_WhenInputTrue_ShouldSetAttribute()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        const bool input = true;
        
        try
        {
            // act
            var result = file.SetReadOnly(input);
            
            // assert
            Assert.True(result.Attributes.HasFlag(FileAttributes.ReadOnly));
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void SetReadOnly_WhenInputFalse_ShouldRemoveAttribute()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        file.Attributes = FileAttributes.ReadOnly;
        const bool input = false;
        
        try
        {
            // act
            var result = file.SetReadOnly(input);
            
            // assert
            Assert.False(result.Attributes.HasFlag(FileAttributes.ReadOnly));
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void SetReadOnly_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.SetReadOnly(true));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region ReadAllText

    [Fact]
    public void ReadAllText_WhenCalled_ShouldReturnAString()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        
        try
        {
            // act
            var result = file.ReadAllText();
            
            // assert
            Assert.Equal("a", result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void ReadAllText_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(file.ReadAllText);
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region ReadAllBytes

    [Fact]
    public void ReadAllBytes_WhenCalled_ShouldReturnBytes()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        
        try
        {
            // act
            var result = file.ReadAllBytes();
            
            // assert
            Assert.NotEmpty(result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void ReadAllBytes_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(file.ReadAllBytes);
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region WriteAllText

    [Fact]
    public void WriteAllText_WhenCalled_ShouldWriteToFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            file.WriteAllText("abc");
            
            // assert
            Assert.True(file.Length > 0);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void WriteAllText_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.WriteAllText("a"));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region WriteAllBytes

    [Fact]
    public void WriteAllBytes_WhenCalled_ShouldWriteToFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "");
        
        try
        {
            // act
            file.WriteAllBytes(new byte[1]);
            
            // assert
            Assert.True(file.Length > 0);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void WriteAllBytes_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.WriteAllBytes([]));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region AppendAllText

    [Fact]
    public void AppendAllText_WhenCalled_ShouldAppendToFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        
        try
        {
            // act
            file.AppendAllText("bc");
            var text = File.ReadAllText(file.FullName);
            
            // assert
            Assert.True(file.Length > 0);
            Assert.Equal("abc", text);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void AppendAllText_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.AppendAllText("a"));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region Rename

    [Fact]
    public void Rename_WhenCalled_ShouldRenameFile()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var file = CreateTemporaryFile(directory, "a");
        var originalFilePath = file.FullName;
        const string newName = "test";
        
        try
        {
            // act
            file.Rename(newName);
            file.Refresh();
            
            // assert
            Assert.Equal(newName, file.Name);
            Assert.True(file.Exists);
            Assert.False(File.Exists(originalFilePath));
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void Rename_WhenFileInfoIsNull_ShouldThrow()
    {
        // arrange
        FileInfo file = null!;
        
        // act
        var result = Record.Exception(() => file.Rename("a"));
            
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Fact]
    public void Rename_WhenNewNameIsNull_ShouldThrow()
    {
        // arrange
        var file = new FileInfo(Path.Combine(Path.GetTempPath(), Path.GetRandomFileName()));
        string newName = null!;
        
        // act
        var result = Record.Exception(() => file.Rename(newName));
            
        // assert
        Assert.IsType<ArgumentException>(result);
    }

    #endregion
}