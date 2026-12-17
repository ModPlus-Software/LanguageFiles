using System.Threading;
using System.Windows;

namespace LangFilesEditor.AutoTranslation.UI.Windows;

/// <summary>
/// Диалог ввода API-ключа для сервиса перевода.
/// При закрытии не через OK — отменяет CancellationTokenSource.
/// </summary>
public partial class ApiKeyInputWindow
{
    private readonly CancellationTokenSource _cts;
    private bool _confirmedWithOk;

    /// <summary>
    /// Введённый API-ключ.
    /// </summary>
    public string ApiKey => TbApiKey?.Text?.Trim() ?? "";

    /// <summary>
    /// Создаёт диалог ввода API-ключа.
    /// </summary>
    /// <param name="cts">Источник отмены. При закрытии без OK вызывается Cancel.</param>
    public ApiKeyInputWindow(CancellationTokenSource cts = null)
    {
        _cts = cts;
        InitializeComponent();
        Closing += OnClosing;
    }

    private void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!_confirmedWithOk)
            _cts?.Cancel();
    }

    private void Ok_OnClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TbApiKey.Text))
        {
            MessageBox.Show("Введите API-ключ.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        _confirmedWithOk = true;
        DialogResult = true;
    }

    private void Cancel_OnClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}