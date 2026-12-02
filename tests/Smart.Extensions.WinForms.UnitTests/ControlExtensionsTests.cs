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
}