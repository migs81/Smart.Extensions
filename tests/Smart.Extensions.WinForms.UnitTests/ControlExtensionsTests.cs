using JetBrains.Annotations;

namespace Smart.Extensions.WinForms.UnitTests;

[TestSubject(typeof(ControlExtensions))]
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
        Exception? exception = null;
        var executedThreadId = 0;

        var uiThread = new Thread(() =>
        {
            using var control = new Control();
            _ = control.Handle;

            var uiThreadId = Environment.CurrentManagedThreadId;

            var workerThread = new Thread(() =>
            {
                try
                {
                    control.InvokeIfRequired(() => executedThreadId = Environment.CurrentManagedThreadId);
                }
                catch (Exception ex)
                {
                    exception = ex;
                }
            });

            workerThread.Start();
            workerThread.Join();

            Assert.Equal(uiThreadId, executedThreadId);
        });

        uiThread.SetApartmentState(ApartmentState.STA);

        // act
        uiThread.Start();
        uiThread.Join();

        // assert
        Assert.Null(exception);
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