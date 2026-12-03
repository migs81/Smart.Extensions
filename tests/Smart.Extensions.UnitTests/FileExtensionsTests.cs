using JetBrains.Annotations;

namespace Smart.Extensions.UnitTests;

[TestSubject(typeof(FileInfoExtensions))]
public class FileExtensionsTests
{
    private static DirectoryInfo CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        return Directory.CreateDirectory(path);
    }

    private static FileInfo CreateTemporaryFile(DirectoryInfo directory, string text, FileAttributes attributes = FileAttributes.None)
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
}