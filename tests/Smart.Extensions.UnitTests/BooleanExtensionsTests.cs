using JetBrains.Annotations;

namespace Smart.Extensions.UnitTests;

[TestSubject(typeof(BooleanExtensions))]
public class BooleanExtensionsTests
{
    #region ToInt
    
    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void ToInt_WhenCalled_ShouldReturnExpectedResult(bool value, int expected)
    {
        // act
        var actual = value.ToInt();
        
        // assert
        Assert.Equal(expected, actual);
    }

    #endregion
    
    #region ToYesNo

    [Theory]
    [InlineData(true, "Yes")]
    [InlineData(false, "No")]
    public void ToYesNo_WhenCalled_ShouldReturnExpectedResult(bool value, string expected)
    {
        // act
        var actual = value.ToYesNo();
        
        // assert
        Assert.Equal(expected, actual);
    }
    
    #endregion

    #region ToString

    [Theory]
    [InlineData(true, "True", "False", "True")]
    [InlineData(false, "Yes", "No", "No")]
    public void ToString_WhenCalled_ShouldReturnExpectedResult(bool value, string ifTrue, string ifFalse, string expected)
    {
        // act
        var actual = value.ToString(ifTrue, ifFalse);
        
        // assert
        Assert.Equal(expected, actual);
    }
    
    [Fact]
    public void ToString_WhenTrueValueIsNull_ShouldThrow()
    {
        // arrange
        string trueValue = null!;
        const string falseValue = "no";
        
        // act
        var result = Record.Exception(() => true.ToString(trueValue, falseValue));
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    [Fact]
    public void ToString_WhenFalseValueIsNull_ShouldThrow()
    {
        // arrange
        const string trueValue = "yes";
        string falseValue = null!;
        
        // act
        var result = Record.Exception(() => true.ToString(trueValue, falseValue));
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
}