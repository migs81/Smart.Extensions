namespace Smart.Extensions.WinForms;

public static class TextBoxExtensions
{
    public static bool IsEmpty(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        return string.IsNullOrEmpty(textBox.Text);
    }

    public static bool IsEmptyOrWhiteSpace(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        return string.IsNullOrWhiteSpace(textBox.Text);
    }

    public static TextBox ScrollToEnd(this TextBox textBox)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));

        textBox.SelectionStart = textBox.TextLength;
        textBox.SelectionLength = 0;
        textBox.ScrollToCaret();
        
        return textBox;
    }
    
    public static void AppendLine(this TextBox textBox, string text)
    {
        if (textBox is null)
            throw new ArgumentNullException(nameof(textBox));
        
        if (text is null)
            throw new ArgumentNullException(nameof(text));

        textBox.AppendText($"{text}{Environment.NewLine}");
    }
}