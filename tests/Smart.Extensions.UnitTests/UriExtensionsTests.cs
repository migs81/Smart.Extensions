using JetBrains.Annotations;

namespace Smart.Extensions.UnitTests;

[TestSubject(typeof(UriExtensions))]
public class UriExtensionsTests
{
    #region IsHttp

    [Fact]
    public static void IsHttp_WhenIsHttp_ShouldBeTrue()
    {
        // arrange
        var uri = new Uri("http://www.abc.com");
        
        // act
        var result = uri.IsHttp();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public static void IsHttp_WhenIsNotHttp_ShouldBeFalse()
    {
        // arrange
        var uri = new Uri("https://www.abc.com");
        
        // act
        var result = uri.IsHttp();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public static void IsHttp_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        Uri uri = null!;
        
        // act
        var result = Record.Exception(() => uri.IsHttp());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsHttps

    [Fact]
    public static void IsHttps_WhenIsHttps_ShouldBeTrue()
    {
        // arrange
        var uri = new Uri("https://www.abc.com");
        
        // act
        var result = uri.IsHttps();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public static void IsHttps_WhenIsNotHttps_ShouldBeFalse()
    {
        // arrange
        var uri = new Uri("http://www.abc.com");
        
        // act
        var result = uri.IsHttps();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public static void IsHttps_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        Uri uri = null!;
        
        // act
        var result = Record.Exception(() => uri.IsHttps());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region IsWeb

    [Theory]
    [InlineData("http://www.abc.com")]
    [InlineData("https://www.abc.com")]
    public static void IsWeb_WhenIsHttpOrHttps_ShouldBeTrue(string url)
    {
        // arrange
        var uri = new Uri(url);
        
        // act
        var result = uri.IsWeb();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public static void IsWeb_WhenIsNotHttpOrHttps_ShouldBeFalse()
    {
        // arrange
        var uri = new Uri("ftp://abc.com");
        
        // act
        var result = uri.IsWeb();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public static void IsWeb_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        Uri uri = null!;
        
        // act
        var result = Record.Exception(() => uri.IsWeb());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region HasQuery

    [Fact]
    public static void HasQuery_WhenHasQuery_ShouldBeTrue()
    {
        // arrange
        var uri = new Uri("https://www.abc.com?q=abc");
        
        // act
        var result = uri.HasQuery();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public static void HasQuery_WhenHasNoQuery_ShouldBeFalse()
    {
        // arrange
        var uri = new Uri("https://www.abc.com");
        
        // act
        var result = uri.HasQuery();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public static void HasQuery_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        Uri uri = null!;
        
        // act
        var result = Record.Exception(() => uri.HasQuery());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
    
    #region HasFragment

    [Fact]
    public static void HasFragment_WhenHasFragment_ShouldBeTrue()
    {
        // arrange
        var uri = new Uri("https://www.abc.com?q=abc#fragment");
        
        // act
        var result = uri.HasFragment();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public static void HasFragment_WhenHasNoFragment_ShouldBeFalse()
    {
        // arrange
        var uri = new Uri("https://www.abc.com?q=abc");
        
        // act
        var result = uri.HasFragment();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public static void HasFragment_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        Uri uri = null!;
        
        // act
        var result = Record.Exception(() => uri.HasFragment());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
}