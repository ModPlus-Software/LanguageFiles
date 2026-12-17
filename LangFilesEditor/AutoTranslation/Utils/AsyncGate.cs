namespace LangFilesEditor.AutoTranslation.Utils;

using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Асинхронная защёлка: процессы ожидают через WaitAsync до вызова Resume.
/// Pause закрывает gate, Resume открывает.
/// </summary>
public class AsyncGate
{
    private volatile TaskCompletionSource<bool> _tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Создаёт защёлку (открыта по умолчанию).
    /// </summary>
    public AsyncGate()
    {
        _tcs.SetResult(true); // открыт по умолчанию
    }

    /// <summary>
    /// Ожидает открытия защёлки. При отмене токена выбрасывает OperationCanceledException.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены.</param>
    /// <returns>Task, завершающийся при открытии защёлки.</returns>
    public Task WaitAsync(CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled(cancellationToken);
        if (!cancellationToken.CanBeCanceled)
            return _tcs.Task;

        var cts = new TaskCompletionSource<bool>();
        cancellationToken.Register(() => cts.TrySetCanceled(cancellationToken));
        return WaitAsyncCore(cts.Task);
    }

    private async Task WaitAsyncCore(Task cancelTask)
    {
        var first = await Task.WhenAny(_tcs.Task, cancelTask).ConfigureAwait(false);
        if (first == cancelTask)
            throw new OperationCanceledException();
        await first.ConfigureAwait(false);
    }

    /// <summary>
    /// Закрывает защёлку. Потоки, вызвавшие WaitAsync, будут ожидать.
    /// </summary>
    public void Pause()
    {
        if (_tcs.Task.IsCompleted)
            _tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
    }

    /// <summary>
    /// Открывает защёлку. Ожидающие потоки продолжают выполнение.
    /// </summary>
    public void Resume()
    {
        _tcs.TrySetResult(true);
    }
}
