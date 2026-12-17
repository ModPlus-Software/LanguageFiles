namespace LangFilesEditor.AutoTranslation.Core.Models;

using System.Collections.ObjectModel;
using System.Threading;
using Utils;
using Structure;

/// <summary>
/// Сессия перевода: узел, элементы, состояние перевода (CT, progress, withComments, excludeLanguage)
/// и guard от параллельного перевода одного Item.
/// </summary>
public class TranslationSession
{
    private readonly HashSet<Item> _itemsInProgress = [];
    private readonly object _guardLock = new();
    private int _completedCount;
    private int _totalCount;
    
    /// <summary>
    /// Сессия с узлом (окно перевода).
    /// </summary>
    public TranslationSession(Node node)
    {
        Node = node;
        PendingItems = new ObservableCollection<Item>();
        PendingItems.Add(TranslationItem.CreateEmpty(""));
    }

    /// <summary>
    /// Сессия без узла.
    /// </summary>
    public TranslationSession()
    {
        Node = null;
        PendingItems = [];
    }
    
    /// <summary>
    /// Элементы для перевода (окно перевода). При Apply добавляются в Node.
    /// </summary>
    public ObservableCollection<Item> PendingItems { get; }
    
    /// <summary>
    /// Коллекция переведённых элементов.
    /// </summary>
    public ObservableCollection<TranslationItem> TranslatedItems { get; } // todo:

    /// <summary>
    /// Коллекция элементов-комментариев к переводам.
    /// </summary>
    public ObservableCollection<CommentItem> Comments { get; } // todo:
    
    // todo: подумать что с этим и как правильно сделать
    /// <summary>
    /// Узел, к которому применяются переводы. Может быть null для быстрого перевода без окна.
    /// </summary>
    public Node Node { get; }

    /// <summary>
    /// Источник токена отмены (для отмены из UI).
    /// </summary>
    public CancellationTokenSource CancellationTokenSource { get; set; }

    /// <summary>Токен отмены перевода.</summary>
    public CancellationToken CancellationToken { get; set; }

    /// <summary>
    /// Прогресс перевода (Completed, Total).
    /// </summary>
    public IProgress<(int Completed, int Total)> Progress { get; set; }

    /// <summary>
    /// Универсальная защёлка: при Pause все потоки ждут до Resume (API-ключ, ошибки и т.п.).
    /// </summary>
    public AsyncGate Gate { get; } = new();

    /// <summary>
    /// Переводить с комментариями.
    /// </summary>
    public bool WithComments { get; set; }

    /// <summary>
    /// Исключить языки из перевода.
    /// </summary>
    public HashSet<string> ExcludeLanguages { get; set; }

    /// <summary>
    /// Количество успешно переведённых элементов.
    /// </summary>
    internal int CompletedCount => _completedCount;

    /// <summary>
    /// Общее количество элементов для перевода.
    /// </summary>
    internal int TotalCount => _totalCount;

    /// <summary>
    /// Установить общее количество элементов (вызывается в начале перевода).
    /// </summary>
    internal void SetTotal(int total)
    {
        _totalCount = total;
    }

    /// <summary>
    /// Отметить успешный перевод одного элемента и вызвать событие прогресса.
    /// </summary>
    internal void NotifyItemTranslated()
    {
        var completed = Interlocked.Increment(ref _completedCount);
        Progress?.Report((completed, _totalCount));
        ItemTranslated?.Invoke(this, new TranslationProgressEventArgs(completed, _totalCount));
    }

    /// <summary>
    /// Событие: требуется ввод API-ключа (нет ключа или он неверный).
    /// </summary>
    public event EventHandler<ApiKeyRequiredEventArgs> ApiKeyRequired;

    /// <summary>
    /// Событие: успешно переведён один элемент (completed, total).
    /// </summary>
    public event EventHandler<TranslationProgressEventArgs> ItemTranslated;

    private readonly object _apiKeyRaiseLock = new();
    private bool _apiKeyRequestRaised;

    /// <summary>
    /// Вызвать событие ApiKeyRequired (один раз при параллельных сбоях).
    /// </summary>
    internal void RaiseApiKeyRequired(string message)
    {
        lock (_apiKeyRaiseLock)
        {
            if (_apiKeyRequestRaised)
                return;
            _apiKeyRequestRaised = true;
            ApiKeyRequired?.Invoke(this, new ApiKeyRequiredEventArgs(message));
        }
    }

    /// <summary>
    /// Сбросить флаг запроса API (вызывать при Resume, чтобы следующий сбой снова показал окно).
    /// </summary>
    internal void ResetApiKeyRequestedFlag()
    {
        lock (_apiKeyRaiseLock)
        {
            _apiKeyRequestRaised = false;
        }
    }

    /// <summary>
    /// Начать перевод Item. Возвращает false, если Item уже переводится.
    /// </summary>
    internal bool TryBeginTranslation(Item item)
    {
        lock (_guardLock)
        {
            if (_itemsInProgress.Contains(item))
                return false;
            _itemsInProgress.Add(item);
            return true;
        }
    }

    /// <summary>Завершить перевод Item.</summary>
    internal void EndTranslation(Item item)
    {
        lock (_guardLock)
        {
            _itemsInProgress.Remove(item);
        }
    }
}