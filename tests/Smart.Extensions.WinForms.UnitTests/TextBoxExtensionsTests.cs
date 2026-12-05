namespace Smart.Extensions.WinForms.UnitTests;

public class TextBoxExtensionsTests
{
    #region IsEmpty

    [Fact]
    public void IsEmpty_WhenIsEmpty_ShouldReturnTrue()
    {
        // arrange
        var textBox = new TextBox();
        
        // act
        var result = textBox.IsEmpty();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public void IsEmpty_WhenIsNotEmpty_ShouldReturnFalse()
    {
        // arrange
        var textBox = new TextBox { Text = "a" };

        // act
        var result = textBox.IsEmpty();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public void IsEmpty_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        TextBox textBox = null!;

        // act
        var result = Record.Exception(() => textBox.IsEmpty());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion
}