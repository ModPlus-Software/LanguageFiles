using System.Windows;
using System.Windows.Input;

namespace LangFilesEditor.AutoTranslation.UI.Windows;

/// <summary>
/// Окно настройки горячих клавиш для перевода (элемент, слово, узел).
/// </summary>
public partial class HotkeySettingsWindow
{
    /// <summary>
    /// Создаёт окно настройки горячих клавиш.
    /// </summary>
    public HotkeySettingsWindow()
    {
        InitializeComponent();
    }

    private void HotkeyBox_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        e.Handled = true;
        var modifiers = (e.KeyboardDevice.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt | ModifierKeys.Shift | ModifierKeys.Windows));
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key == Key.LeftCtrl || key == Key.RightCtrl || key == Key.LeftAlt || key == Key.RightAlt ||
            key == Key.LeftShift || key == Key.RightShift || key == Key.LWin || key == Key.RWin)
        {
            return;
        }

        if (key == Key.Back || key == Key.Delete)
        {
            if (sender is System.Windows.Controls.TextBox tb)
            {
                tb.Text = string.Empty;
            }
            return;
        }

        var display = GetKeyDisplay(modifiers, key);
        if (sender is System.Windows.Controls.TextBox textBox)
        {
            textBox.Text = display;
        }
    }

    private static string GetKeyDisplay(ModifierKeys modifiers, Key key)
    {
        var parts = new List<string>();
        if ((modifiers & ModifierKeys.Control) != 0)
        {
            parts.Add("Ctrl");
        }
        if ((modifiers & ModifierKeys.Alt) != 0)
        {
            parts.Add("Alt");
        }
        if ((modifiers & ModifierKeys.Shift) != 0)
        {
            parts.Add("Shift");
        }
        if ((modifiers & ModifierKeys.Windows) != 0)
        {
            parts.Add("Win");
        }
        parts.Add(key.ToString());
        return string.Join("+", parts);
    }

    private void Ok_OnClick(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void Cancel_OnClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}