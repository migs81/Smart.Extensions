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
            Assert.Equal(0, result);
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
}