namespace Smart.Extensions.WinForms;

public static class TextBoxExtensions
{
    #region Is

    /// <summary>
    /// Determines whether the text box contains no text.
    /// </summary>
    /// <param name="textBox">The text box to check.</param>
    /// <returns><see langword="true"/> if the text box is empty; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="textBox"/> is <see langword="null"/>.</exception>
    public static bool IsEmpty(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        return string.IsNullOrEmpty(textBox.Text);
    }

    /// <summary>
    /// Determines whether the text box contains no text or only white-space characters.
    /// </summary>
    /// <param name="textBox">The text box to check.</param>
    /// <returns><see langword="true"/> if the text box is empty or contains only white-space characters; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="textBox"/> is <see langword="null"/>.</exception>
    public static bool IsEmptyOrWhiteSpace(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        return string.IsNullOrWhiteSpace(textBox.Text);
    }

    #endregion

    #region ScrollToEnd

    /// <summary>
    /// Scrolls the text box to the end of its text.
    /// </summary>
    /// <param name="textBox">The text box to scroll.</param>
    /// <returns>The specified text box.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="textBox"/> is <see langword="null"/>.</exception>
    public static TextBox ScrollToEnd(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));

        textBox.SelectionStart = textBox.TextLength;
        textBox.SelectionLength = 0;
        textBox.ScrollToCaret();
        
        return textBox;
    }

    #endregion

    #region AppendLine

    /// <summary>
    /// Appends the specified text followed by a line terminator to the text box.
    /// </summary>
    /// <param name="textBox">The text box to append the text to.</param>
    /// <param name="text">The text to append.</param>
    /// <exception cref="ArgumentNullException"><paramref name="textBox"/> or <paramref name="text"/> is <see langword="null"/>.</exception>
    public static void AppendLine(this TextBox textBox, string text = "")
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        textBox.AppendText($"{text}{Environment.NewLine}");
    }

    #endregion
}