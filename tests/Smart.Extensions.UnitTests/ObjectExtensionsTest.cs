using JetBrains.Annotations;

namespace Smart.Extensions.UnitTests;

[TestSubject(typeof(ObjectExtensions))]
public class ObjectExtensionsTest
{
    #region GetValueOrDefault

    [Fact]
    public void GetValueOrDefault_ValidInput_ShouldReturnValue()
    {
        // arrange
        var list = new List<string>() { "a", "b", "c" };
        
        // act
        var result = list.GetValueOrDefault();
        
        // assert
        Assert.NotNull(result);
    }
    
    [Fact]
    public void GetValueOrDefault_WrongInput_ShouldReturnDefaultValue()
    {
        // arrange
        List<string> list = null;
        
        // act
        var result = list.GetValueOrDefault();
        
        // assert
        Assert.Null(result);
    }
    
    #endregion

    #region GetOrSetValue
    
    [Fact]
    public void GetOrSetValue_NullSource_ShouldReturnValue()
    {
        // arrange
        List<string> source = null;
        var value = new List<string>() { "a", "b", "c" };
        
        // act
        var result = source.GetOrSetValue(value);
        
        // assert
        Assert.Equal(value, result);
    }
    
    [Fact]
    public void GetOrSetValue_NullValue_ShouldReturnSource()
    {
        // arrange
        List<string> source = null;
        List<string> value = null;
        
        // act
        var result = source.GetOrSetValue(value);
        
        // assert
        Assert.Null(result);
    }
    
    [Fact]
    public void GetOrSetValue_ValidInput_ShouldReturnSource()
    {
        // arrange
        var list1 = new List<string>() { "a", "b" };
        var list2 = new List<string>() { "a", "b", "c" };
        
        // act
        var result = list1.GetOrSetValue(list2);
        
        // assert
        Assert.Equal(list1, result);
    }
    
    #endregion

    #region ReplaceIf

    [Fact]
    public void ReplaceIf_NullValue_ShouldThrowException()
    {
        // arrange
        var source = "old";
        string value = null!;
        
        // act
        var result =  Record.Exception(() => source.ReplaceIf(_ => source.Length == 3, value));
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    [Fact]
    public void ReplaceIf_WrongInput_ShouldReturnSource()
    {
        // arrange
        const string source = "old";
        const string value = "new";
        
        // act
        var result = source.ReplaceIf(_ => source == "old2", "new");
        
        // assert
        Assert.NotEqual(value, result);
        Assert.Equal(source, result);
    }
    
    [Fact]
    public void ReplaceIf_ValidInput_ShouldReturnNewValue()
    {
        // arrange
        const string source = "old";
        const string value = "new";
        
        // act
        var result = source.ReplaceIf(_ => source == "old", "new");
        
        // assert
        Assert.NotEqual(source, result);
        Assert.Equal(value, result);
    }
    
    #endregion
    
    #region If

    [Fact]
    public void If_NullValue_ShouldThrowException()
    {
        // arrange
        string? source = null;
        
        // act
        var result = Record.Exception(() => source.If(text => text.Length == 3, text => text.Trim()));
        
        // assert
        Assert.IsType<NullReferenceException>(result);
    }
    
    [Fact]
    public void If_ValidInput_ShouldReturnNewValue()
    {
        // arrange
        const string source = "old";
        const string value = "new";
        
        // act
        var result = source.If(text => text.Length == 3, text => value);
        
        // assert
        Assert.Equal(value, result);
    }
    
    [Fact]
    public void If_WrongInput_ShouldReturnOldValue()
    {
        // arrange
        const string oldValue = "old";
        const string newValue = "new";
        
        // act
        var result = oldValue.If(text => text.Length != 3, text => newValue);
        
        // assert
        Assert.NotEqual(newValue, result);
        Assert.Equal(oldValue, result);
    }
    
    #endregion
}