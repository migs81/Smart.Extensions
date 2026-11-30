using JetBrains.Annotations;

namespace Smart.Extensions.UnitTests;

[TestSubject(typeof(GuidExtensions))]
public class GuidExtensionsTests
{
    #region IsEmpty
    
    [Fact]
    public void IsEmpty_WhenEmpty_ShouldBeTrue()
    {
        // arrange
        var guid = Guid.Empty;
        
        // act
        var actual = guid.IsEmpty();
        
        // assert
        Assert.True(actual);
    }

    [Fact]
    public void IsEmpty_WhenNotEmpty_ShouldBeFalse()
    {
        // arrange
        var guid = Guid.NewGuid();
        
        // act
        var actual = guid.IsEmpty();
        
        // assert
        Assert.False(actual);
    }
    
    #endregion
    
    #region IsNotEmpty
    
    [Fact]
    public void IsNotEmpty_WhenNotEmpty_ShouldBeTrue()
    {
        // arrange
        var guid = Guid.NewGuid();
        
        // act
        var actual = guid.IsNotEmpty();
        
        // assert
        Assert.True(actual);
    }
    
    [Fact]
    public void IsNotEmpty_WhenEmpty_ShouldBeFalse()
    {
        // arrange
        var guid = Guid.Empty;
        
        // act
        var actual = guid.IsNotEmpty();
        
        // assert
        Assert.False(actual);
    }
    
    #endregion

    #region ToShortString

    [Fact]
    public void ToShortString_WhenCalled_ShouldReturnGuidWithoutHyphens()
    {
        // arrange
        var guid = Guid.Parse("550e8400-e29b-41d4-a716-446655440000");
        const string expected = "550e8400e29b41d4a716446655440000";

        // act
        var actual = guid.ToShortString();

        // assert
        Assert.Equal(expected, actual);
    }

    #endregion
}