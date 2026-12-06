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

    #region Find

    /// <summary>
    /// Finds a child control of the specified type with the specified name.
    /// </summary>
    /// <typeparam name="TControl">The type of the control to find.</typeparam>
    /// <param name="control">The parent control to search within.</param>
    /// <param name="name">The name of the control to find.</param>
    /// <returns>The found control, or <see langword="null"/> if no matching control was found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="control"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/>, empty, or consists only of white-space characters.</exception>
    public static TControl? FindControl<TControl>(this Control control, string name) where TControl : Control
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("The control name cannot be null or whitespace.", nameof(name));

        foreach (Control child in control.Controls)
        {
            if (child is TControl typedControl && child.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                return typedControl;

            var result = child.FindControl<TControl>(name);

            if (result is not null)
                return result;
        }

        return null;
    }

    /// <summary>
    /// Attempts to find a child control of the specified type with the specified name.
    /// </summary>
    /// <typeparam name="TControl">The type of the control to find.</typeparam>
    /// <param name="control">The parent control to search within.</param>
    /// <param name="name">The name of the control to find.</param>
    /// <param name="result">When this method returns, contains the found control, or <see langword="null"/> if no matching control was found.</param>
    /// <returns><see langword="true"/> if a matching control was found; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="control"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException"><paramref name="name"/> is <see langword="null"/>, empty, or consists only of white-space characters.</exception>
    public static bool TryFindControl<TControl>(this Control control, string name, out TControl? result) where TControl : Control
    {
        if (control is null)
            throw new ArgumentNullException(nameof(control));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("The control name cannot be null or whitespace.", nameof(name));
        
        foreach (Control child in control.Controls)
        {
            if (child is TControl tControl && string.Equals(child.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                result = tControl;
                return true;
            }

            if (child.TryFindControl(name, out result))
                return true;
        }

        result = null;
        return false;
    }
    
    #endregion
}