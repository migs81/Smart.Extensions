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
    
    #region IsEmptyOrWhiteSpace

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public void IsEmptyOrWhiteSpace_WhenIsEmptyOrWhiteSpace_ShouldReturnTrue(string text)
    {
        // arrange
        var textBox = new TextBox{ Text = text };
        
        // act
        var result = textBox.IsEmptyOrWhiteSpace();
        
        // assert
        Assert.True(result);
    }
    
    [Fact]
    public void IsEmptyOrWhiteSpace_WhenIsNotEmptyOrWhiteSpace_ShouldReturnFalse()
    {
        // arrange
        var textBox = new TextBox { Text = "a" };

        // act
        var result = textBox.IsEmptyOrWhiteSpace();
        
        // assert
        Assert.False(result);
    }

    [Fact]
    public void IsEmptyOrWhiteSpace_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        TextBox textBox = null!;

        // act
        var result = Record.Exception(() => textBox.IsEmptyOrWhiteSpace());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion

    #region ScrollToEnd

    [Fact]
    public void ScrollToEnd_WhenCalled_ShouldReturnScrollToEnd()
    {
        // arrange
        var textBox = new TextBox
        {
            Text = $"a{Environment.NewLine}b{Environment.NewLine}c"
        };

        // act
        var result = textBox.ScrollToEnd();
        
        // assert
        Assert.True(result.SelectionStart == textBox.Text.Length);
    }

    [Fact]
    public void ScrollToEnd_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        TextBox textBox = null!;

        // act
        var result = Record.Exception(() => textBox.ScrollToEnd());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion

    #region AppendLine

    [Fact]
    public void AppendLine_WhenCalled_ShouldAppendLine()
    {
        // arrange
        var textBox = new TextBox();

        // act
        textBox.AppendLine($"abc");
        
        // assert
        Assert.Equal($"abc{Environment.NewLine}", textBox.Text);
    }
    
    [Fact]
    public void AppendLine_WhenTextBoxIsNull_ShouldThrow()
    {
        // arrange
        TextBox textBox = null!;

        // act
        var result = Record.Exception(() => textBox.AppendLine());
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Fact]
    public void AppendLine_WhenTextIsNull_ShouldThrow()
    {
        // arrange
        var textBox = new TextBox();
        string text = null!;
        
        // act
        var result = Record.Exception(() => textBox.AppendLine(text));
        
        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
}