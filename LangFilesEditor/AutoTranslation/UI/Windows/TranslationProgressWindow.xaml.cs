using System.Threading;
using System.Windows;

namespace LangFilesEditor.AutoTranslation.UI.Windows;

/// <summary>
/// Окно прогресса перевода ноды. При закрытии не через OK — отменяет сессию.
/// </summary>
public partial class TranslationProgressWindow
{
    private readonly CancellationTokenSource _cts;
    private bool _closedViaOk;

    /// <summary>
    /// Создаёт окно прогресса перевода.
    /// </summary>
    /// <param name="cts">Источник отмены (при закрытии без OK вызывается Cancel).</param>
    /// <param name="total">Общее число элементов для перевода.</param>
    public TranslationProgressWindow(CancellationTokenSource cts, int total)
    {
        _cts = cts;
        InitializeComponent();
        ProgressBar.Maximum = total;
        TbStatus.Text = $"0 из {total}";
        Closing += OnClosing;
    }

    private void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!_closedViaOk)
            _cts?.Cancel();
    }

    /// <summary>
    /// Обновить отображаемый прогресс («X из Y»).
    /// </summary>
    /// <param name="completed">Число переведённых элементов.</param>
    /// <param name="total">Общее число элементов.</param>
    public void Report(int completed, int total)
    {
        Dispatcher.Invoke(() =>
        {
            TbStatus.Text = $"{completed} из {total}";
            ProgressBar.Value = completed;
            if (completed >= total && total > 0)
                BtnOk.IsEnabled = true;
        });
    }

    private void Ok_OnClick(object sender, RoutedEventArgs e)
    {
        _closedViaOk = true;
        Close();
    }
}
