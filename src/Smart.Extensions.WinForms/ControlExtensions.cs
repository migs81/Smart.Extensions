namespace Smart.Extensions.WinForms;

public static class ControlExtensions
{
    #region InvokeIfRequired

    public static Control InvokeIfRequired(this Control control, Action action)
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        if (action is null)
            throw new ArgumentNullException(nameof(action));

        if (control.InvokeRequired)
            control.Invoke(action);
        else
            action();

        return control;
    }

    #endregion
    
    #region Set

    public static Control SetEnabled(this Control control, bool value)
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        control.Enabled = value;
        return control;
    }
    
    public static Control SetVisible(this Control control, bool value)
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        control.Visible = value;
        return control;
    }
    
    public static Control SetText(this Control control, string text)
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        control.Text = text;
        return control;
    }

    #endregion

    #region Clear

    public static Control Clear(this Control control)
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        control.Text = "";
        return control;
    }

    #endregion
}