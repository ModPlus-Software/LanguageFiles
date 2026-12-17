namespace LangFilesEditor.AutoTranslation.UI;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Facades;
using Services;
using Core.Models;
using Utils;
using Structure;

/// <summary>
/// ViewModel для окна перевода. Не хранит PendingItems — получает их через TranslationSession.
/// </summary>
public class TranslationWindowViewModel : ObservableObject
{
    private readonly TranslationFacade _facade;
    private readonly TranslationSession _session;
    private readonly Action _onApplyAndClose;
    private string _translationStatus = "";

    /// <summary>
    /// Создаёт ViewModel окна перевода.
    /// </summary>
    /// <param name="facade">Фасад перевода.</param>
    /// <param name="session">Сессия перевода.</param>
    /// <param name="onApplyAndClose">Действие при нажатии Apply.</param>
    public TranslationWindowViewModel(TranslationFacade facade, TranslationSession session, Action onApplyAndClose = null)
    {
        _facade = facade;
        _session = session;
        _onApplyAndClose = onApplyAndClose;
        _session.PendingItems.CollectionChanged += OnPendingItemsChanged;
    }

    /// <summary>Доступные сервисы перевода.</summary>
    public IEnumerable<Service> Services => _facade.GetServices();

    /// <summary>Выбранный сервис перевода.</summary>
    public Service SelectedService
    {
        get => _facade.GetCurrentService();
        set
        {
            _facade.SetCurrentService(value);
            // todo: _facade.SaveSettings();
            OnPropertyChanged();
            OnPropertyChanged(nameof(Models));
            OnPropertyChanged(nameof(SelectedModelChoice));
            OnPropertyChanged(nameof(HasModels));
            OnPropertyChanged(nameof(SupportsTranslationComments));
        }
    }

    /// <summary>Модели выбранного AI-сервиса.</summary>
    public IEnumerable<ModelInfo> Models => SelectedService.Models ?? [];

    /// <summary>Выбранная модель AI.</summary>
    public ModelInfo SelectedModelChoice
    {
        get => _facade.GetCurrentModelChoice();
        set
        {
            _facade.SetCurrentModel(value);
            // todo: _facade.SaveSettings();
            OnPropertyChanged();
        }
    }

    /// <summary>Есть ли у выбранного сервиса модели для выбора.</summary>
    public bool HasModels => SelectedService is AIService && (SelectedService.Models?.Count ?? 0) > 0;
    /// <summary>Поддерживает ли сервис перевод с комментариями.</summary>
    public bool SupportsTranslationComments => _facade.SupportsTranslationComments();
    /// <summary>Есть ли у сессии узел (окно перевода с узлом).</summary>
    public bool HasNode => _session.Node != null;

    /// <summary>Флаг: переводить с комментариями.</summary>
    public bool TranslateWithComments
    {
        get => _session.WithComments;
        set { _session.WithComments = value; OnPropertyChanged(); }
    }

    /// <summary>Элементы для перевода в окне.</summary>
    public ObservableCollection<Item> PendingItems => _session.PendingItems;

    /// <summary>Текущий статус перевода (для отображения).</summary>
    public string TranslationStatus => _translationStatus;

    /// <summary>Команда «Перевести».</summary>
    public ICommand TranslateCommand =>
        new RelayCommand(() => LangFilesEditor.Utils.SafeExecuteAsync(TranslatePendingItems));
    
    /// <summary>Команда «Применить» (применить переводы к узлу и закрыть окно).</summary>
    public ICommand ApplyCommand => new RelayCommand(
        () =>
    {
        _facade.ApplyPendingItemsToNode(_session);
        _session.PendingItems.Clear();
        _session.PendingItems.Add(TranslationItem.CreateEmpty());
        _onApplyAndClose?.Invoke();
    },
    _ => HasNode && _session.PendingItems.Any(i => i is not CommentItem && i.HasAnyValueInternal()));

    /// <summary>Команда «Добавить строку» (добавить элемент для перевода).</summary>
    public ICommand AddRowCommand => new RelayCommand(AddPendingRow, _ => HasNode);
    
    private async Task TranslatePendingItems()
    {
        EnsureSessionCanTranslate();
        _session.WithComments = TranslateWithComments;
        await _facade.TranslatePendingItemsAsync(_session);
    }

    private void AddPendingRow()
    {
        var lastNonComment = _session.PendingItems.LastOrDefault(i => i is not CommentItem) as TranslationItem;
        var newItem = TranslationItem.CreateEmpty(ItemNameUtils.GetNextName(lastNonComment));
        _session.PendingItems.Add(newItem);
    }

    /// <summary>
    /// Восстанавливает CancellationTokenSource, если он был отменён (напр. при закрытии диалога API-ключа).
    /// </summary>
    private void EnsureSessionCanTranslate()
    {
        if (_session.CancellationTokenSource == null || _session.CancellationTokenSource.IsCancellationRequested)
        {
            _session.CancellationTokenSource = new CancellationTokenSource();
            _session.CancellationToken = _session.CancellationTokenSource.Token;
            _session.ResetApiKeyRequestedFlag();
        }
    }

    private void OnPendingItemsChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
    }
}