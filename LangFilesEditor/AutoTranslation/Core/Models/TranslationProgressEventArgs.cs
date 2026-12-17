namespace LangFilesEditor.AutoTranslation.Core.Models;

/// <summary>
/// Аргументы события прогресса перевода (completed, total).
/// </summary>
public class TranslationProgressEventArgs : EventArgs
{
    /// <summary>Количество переведённых элементов.</summary>
    public int Completed { get; }
    /// <summary>Общее количество элементов.</summary>
    public int Total { get; }

    /// <summary>
    /// Создаёт аргументы события прогресса.
    /// </summary>
    /// <param name="completed">Количество переведённых.</param>
    /// <param name="total">Общее количество.</param>
    public TranslationProgressEventArgs(int completed, int total)
    {
        Completed = completed;
        Total = total;
    }
}
