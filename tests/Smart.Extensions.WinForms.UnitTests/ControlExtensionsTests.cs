namespace Smart.Extensions.WinForms.UnitTests;

public class ControlExtensionsTests
{
    #region InvokeIfRequired

    [Fact]
    public void InvokeIfRequired_WhenCalledOnSameThread_ShouldExecuteAction()
    {
        // arrange
        using var control = new Control();
        var executed = false;

        // act
        var result = control.InvokeIfRequired(() => executed = true);

        // assert
        Assert.True(executed);
        Assert.Same(control, result);
    }
    
    [Fact]
    public void InvokeIfRequired_WhenCalledFromAnotherThread_ShouldExecuteActionOnControlThread()
    {
        // arrange
        var exception = (Exception?)null;
        var executedThreadId = 0;
        var uiThreadId = 0;

        var uiThread = new Thread(() =>
        {
            using var control = new Control();

            uiThreadId = Environment.CurrentManagedThreadId;

            control.CreateControl();

            var workerThread = new Thread(() =>
            {
                try
                {
                    control.InvokeIfRequired(() =>
                    {
                        executedThreadId = Environment.CurrentManagedThreadId;
                        Application.ExitThread();
                    });
                }
                catch (Exception ex)
                {
                    exception = ex;
                    Application.ExitThread();
                }
            });

            workerThread.Start();

            Application.Run();
        });

        uiThread.SetApartmentState(ApartmentState.STA);

        // act
        uiThread.Start();
        uiThread.Join();

        // assert
        Assert.Null(exception);
        Assert.Equal(uiThreadId, executedThreadId);
    }
    
    [Fact]
    public void InvokeIfRequired_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;
        
        // act
        var result = Record.Exception(() => control.InvokeIfRequired(() => _ = true));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }
    
    #endregion

    #region SetEnabled

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SetEnabled_WhenCalled_ShouldSetProperty(bool enabled)
    {
        // arrange
        using var control = new Control();

        // act
        control.SetEnabled(enabled);

        // assert
        Assert.Equal(enabled, control.Enabled);
    }
    
    [Fact]
    public void SetEnabled_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;
        
        // act
        var result = Record.Exception(() => control.SetEnabled(true));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion

    #region SetVisible

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SetVisible_WhenCalled_ShouldSetProperty(bool visible)
    {
        // arrange
        using var control = new Control();

        // act
        control.SetVisible(visible);

        // assert
        Assert.Equal(visible, control.Enabled);
    }
    
    [Fact]
    public void SetVisible_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;
        
        // act
        var result = Record.Exception(() => control.SetVisible(true));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion

    #region SetText

    [Theory]
    [InlineData("abc")]
    [InlineData("test")]
    public void SetText_WhenCalled_ShouldSetProperty(string text)
    {
        // arrange
        using var control = new Control();

        // act
        control.SetText(text);

        // assert
        Assert.Equal(text, control.Text);
    }
    
    [Fact]
    public void SetText_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;
        
        // act
        var result = Record.Exception(() => control.SetText("abc"));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion

    #region Clear

    [Fact]
    public void Clear_WhenCalled_ShouldClearTextProperty()
    {
        // arrange
        using var control = new Control();

        // act
        control.Clear();

        // assert
        Assert.Empty(control.Text);
    }
    
    [Fact]
    public void Clear_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;
        
        // act
        var result = Record.Exception(control.Clear);

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    #endregion
    
    #region FindControl
    
    [Fact]
    public void FindControl_WhenControlExists_ShouldReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.FindControl<TextBox>("txtUsername");

        // assert
        Assert.Same(textBox, result);
    }

    [Fact]
    public void FindControl_WhenControlDoesNotExist_ShouldReturnNull()
    {
        // arrange
        using var parent = new Panel();

        // act
        var result = parent.FindControl<TextBox>("txtUsername");

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void FindControl_WhenControlIsNested_ShouldReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var child = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        child.Controls.Add(textBox);
        parent.Controls.Add(child);

        // act
        var result = parent.FindControl<TextBox>("txtUsername");

        // assert
        Assert.Same(textBox, result);
    }

    [Fact]
    public void FindControl_WhenNameIsCaseInsensitive_ShouldReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.FindControl<TextBox>("TXTUSERNAME");

        // assert
        Assert.Same(textBox, result);
    }

    [Fact]
    public void FindControl_WhenControlHasDifferentType_ShouldReturnNull()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.FindControl<Button>("txtUsername");

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void FindControl_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;

        // act
        var result = Record.Exception(() => control.FindControl<TextBox>("txtUsername"));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Theory]
    [InlineData(null, typeof(ArgumentNullException))]
    [InlineData("",  typeof(ArgumentException))]
    [InlineData(" ",  typeof(ArgumentException))]
    public void FindControl_WhenNameIsInvalid_ShouldThrow(string? name, Type expectedException)
    {
        // arrange
        var control = new TextBox();

        // act
        var result = Record.Exception(() => control.FindControl<TextBox>(name!));

        // assert
        Assert.IsType(expectedException, result);
    }
    
    #endregion
    
    #region TryFindControl
    
    [Fact]
    public void TryFindControl_WhenControlExists_ShouldBeTrueAndReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.TryFindControl<TextBox>("txtUsername", out var control);

        // assert
        Assert.True(result);
        Assert.Same(textBox, control);
    }

    [Fact]
    public void TryFindControl_WhenControlDoesNotExist_ShouldBeFalse()
    {
        // arrange
        using var parent = new Panel();

        // act
        var result = parent.TryFindControl<TextBox>("txtUsername", out var control);

        // assert
        Assert.False(result);
        Assert.Null(control);
    }

    [Fact]
    public void TryFindControl_WhenControlIsNested_ShouldBeTrueAndReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var child = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        child.Controls.Add(textBox);
        parent.Controls.Add(child);

        // act
        var result = parent.TryFindControl<TextBox>("txtUsername", out var control);

        // assert
        Assert.True(result);
        Assert.Same(textBox, control);
    }

    [Fact]
    public void TryFindControl_WhenNameIsCaseInsensitive_ShouldBeTrueAndReturnControl()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.TryFindControl<TextBox>("TXTUSERNAME", out var control);

        // assert
        Assert.True(result);
        Assert.Same(textBox, control);
    }

    [Fact]
    public void TryFindControl_WhenControlHasDifferentType_ShouldBeFalse()
    {
        // arrange
        using var parent = new Panel();
        using var textBox = new TextBox();
        textBox.Name = "txtUsername";

        parent.Controls.Add(textBox);

        // act
        var result = parent.TryFindControl<Button>("txtUsername", out var control);

        // assert
        Assert.False(result);
        Assert.Null(control);
    }

    [Fact]
    public void TryFindControl_WhenControlIsNull_ShouldThrow()
    {
        // arrange
        Control control = null!;

        // act
        var result = Record.Exception(() => control.TryFindControl<TextBox>("txtUsername", out _));

        // assert
        Assert.IsType<ArgumentNullException>(result);
    }

    [Theory]
    [InlineData(null, typeof(ArgumentNullException))]
    [InlineData("",  typeof(ArgumentException))]
    [InlineData(" ",  typeof(ArgumentException))]
    public void TryFindControl_WhenNameIsInvalid_ShouldThrow(string? name, Type expectedException)
    {
        // arrange
        var control = new TextBox();

        // act
        var result = Record.Exception(() => control.TryFindControl<TextBox>(name!, out _));

        // assert
        Assert.IsType(expectedException, result);
    }
    
    #endregion
}