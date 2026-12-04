using JetBrains.Annotations;

namespace Smart.Extensions.IO.UnitTests;

[TestSubject(typeof(DirectoryInfoExtensions))]
public class DirectoryInfoExtensionsTests
{
    private static DirectoryInfo CreateTemporaryDirectory()
    {
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        return Directory.CreateDirectory(path);
    }

    private static DirectoryInfo CreateTemporarySubdirectory(DirectoryInfo directory) => 
        directory.CreateSubdirectory("sub");

    private static void CreateTemporaryFile(DirectoryInfo directory)
    {
        var path = Path.Combine(directory.FullName, $"{Guid.NewGuid()}.txt");
        File.WriteAllText(path, string.Empty);
    }
    
    #region IsEmpty
    
    [Fact]
    public void IsEmpty_WhenDirectoryIsEmpty_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();

        try
        {
            // act
            var result = directory.IsEmpty();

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
    public void IsEmpty_WhenDirectoryIsNotEmpty_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var parentDirectory = directory.Parent!;
        
        try
        {
            // act
            var result = parentDirectory.IsEmpty();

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
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.IsEmpty());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsRoot
    
    [Fact]
    public void IsRoot_WhenDirectoryIsRoot_ShouldReturnTrue()
    {
        // arrange
        var directory = new DirectoryInfo(Path.GetPathRoot(Path.GetTempPath())!);

        // act
        var result = directory.IsRoot();

        // assert
        Assert.True(result);
    }

    [Fact]
    public void IsRoot_WhenDirectoryIsNotRoot_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.IsRoot();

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
    public void IsRoot_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.IsRoot());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region HasFiles
    
    [Fact]
    public void HasFiles_WhenDirectoryHasFiles_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporaryFile(directory);

        try
        {
            // act
            var result = directory.HasFiles();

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
    public void HasFiles_WhenDirectoryHasNoFiles_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.HasFiles();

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
    public void HasFiles_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.HasFiles());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region HasDirectories
    
    [Fact]
    public void HasDirectories_WhenDirectoryHasSubdirectories_ShouldReturnTrue()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporarySubdirectory(directory);
        
        try
        {
            // act
            var result = directory.HasDirectories();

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
    public void HasDirectories_WhenDirectoryHasNoSubdirectories_ShouldReturnFalse()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.HasDirectories();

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
    public void HasDirectories_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.HasDirectories());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetFileCount
    
    [Fact]
    public void GetFileCount_WhenDirectoryHasFiles_ShouldReturnFileCount()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporaryFile(directory);

        try
        {
            // act
            var result = directory.GetFileCount();

            // assert
            Assert.Equal(1, result);
        }
        finally
        {
            if (directory.Exists) 
                directory.Delete(true);
        }
    }

    [Fact]
    public void GetFileCount_WhenDirectoryHasNoFiles_ShouldReturnZero()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.GetFileCount();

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
    public void GetFileCount_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.GetFileCount());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetFileCountRecursive
    
    [Fact]
    public void GetFileCountRecursive_WhenSubDirectoryHasFiles_ShouldReturnFileCount()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var subdirectory = CreateTemporarySubdirectory(directory);
        CreateTemporaryFile(subdirectory);

        try
        {
            // act
            var result = directory.GetFileCountRecursive();

            // assert
            Assert.Equal(1, result);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }

    [Fact]
    public void GetFileCountRecursive_WhenSubDirectoryHasNoFiles_ShouldReturnZero()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporarySubdirectory(directory);
        
        try
        {
            // act
            var result = directory.GetFileCountRecursive();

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
    public void GetFileCountRecursive_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.GetFileCountRecursive());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetDirectoryCount
    
    [Fact]
    public void GetDirectoryCount_WhenDirectoryHasSubdirectories_ShouldReturnDirectoryCount()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporarySubdirectory(directory);
        
        try
        {
            // act
            var result = directory.GetDirectoryCount();

            // assert
            Assert.Equal(1, result);
        }
        finally
        {
            if (directory.Exists) 
                directory.Delete(true);
        }
    }

    [Fact]
    public void GetDirectoryCount_WhenDirectoryHasNoSubdirectories_ShouldReturnZero()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.GetDirectoryCount();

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
    public void GetDirectoryCount_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.GetDirectoryCount());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region GetDirectoryCountRecursive
    
    [Fact]
    public void GetDirectoryCountRecursive_WhenDirectoryHasSubdirectories_ShouldReturnDirectoryCount()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        var subdirectory = CreateTemporarySubdirectory(directory);
        subdirectory.CreateSubdirectory("sub2");
        
        try
        {
            // act
            var result = directory.GetDirectoryCountRecursive();

            // assert
            Assert.Equal(2, result);
        }
        finally
        {
            if (directory.Exists) 
                directory.Delete(true);
        }
    }

    [Fact]
    public void GetDirectoryCountRecursive_WhenDirectoryHasNoSubdirectories_ShouldReturnZero()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.GetDirectoryCountRecursive();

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
    public void GetDirectoryCountRecursive_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(() => directory.GetDirectoryCountRecursive());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region CreateIfNotExists
    
    [Fact]
    public void CreateIfNotExists_WhenDirectoryExists_ShouldReturnDirectory()
    {
        // arrange
        var directory = CreateTemporaryDirectory();

        try
        {
            // act
            var doesExist = directory.Exists;
            var result = directory.CreateIfNotExists();

            // assert
            Assert.True(doesExist);
            Assert.True(directory.Exists);
            Assert.Equal(directory.FullName, result.FullName);
        }
        finally
        {
            if (directory.Exists)
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void CreateIfNotExists_WhenDirectoryDoesNotExist_ShouldCreateDirectory()
    {
        // arrange
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var directory =  new DirectoryInfo(path);
        
        try
        {
            // act
            var doesExist = directory.Exists;
            var result = directory.CreateIfNotExists();

            // assert
            Assert.False(doesExist);
            Assert.True(directory.Exists);
            Assert.Equal(directory.FullName, result.FullName);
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
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(directory.CreateIfNotExists);
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region Clear
    
    [Fact]
    public void Clear_WhenDirectoryHasContent_ShouldRemoveDirectoryContent()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        CreateTemporarySubdirectory(directory);
        CreateTemporaryFile(directory);
        
        try
        {
            // act
            var result = directory.Clear();

            // assert
            Assert.True(result.Exists);
            Assert.Empty(result.GetDirectories());
            Assert.Empty(result.GetFiles());
        }
        finally
        {
            if (directory.Exists) 
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void Clear_WhenDirectoryHasNoContent_ShouldReturnDirectory()
    {
        // arrange
        var directory = CreateTemporaryDirectory();
        
        try
        {
            // act
            var result = directory.Clear();

            // assert
            Assert.True(result.Exists);
            Assert.IsType<DirectoryInfo>(result);
            Assert.Equal(directory.FullName, result.FullName);
        }
        finally
        {
            if (directory.Exists) 
                directory.Delete(true);
        }
    }
    
    [Fact]
    public void Clear_WhenInputIsNull_ShouldThrow()
    {
        // arrange
        DirectoryInfo directory = null!;
        
        // act
        var result = Record.Exception(directory.Clear);
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
}