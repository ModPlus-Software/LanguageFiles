namespace LangFilesEditor.AutoTranslation.Core.Models;

using System.ComponentModel;
using Interfaces;
using Utils;
using Structure;

/// <summary>
/// Элемент для окна перевода. Отслеживает, изменил ли пользователь русский текст вручную.
/// </summary>
public class TranslationItem : Item
{
    private string _lastTranslatedRussian = "";

    private Item _parent;
    
    private CommentItem _comment;

    /// <summary>Элемент с комментариями к переводу (если есть).</summary>
    public CommentItem Comment
    {
        get => _comment;
    }
    
    private TranslationItem() { }

    /// <summary>
    /// Создаёт пустой элемент перевода.
    /// </summary>
    /// <param name="name">Имя элемента.</param>
    /// <returns>Новый элемент с пустыми значениями по всем языкам.</returns>
    public static TranslationItem CreateEmpty(string name = "")
    {
        var item = new TranslationItem { Name = name };
        
        foreach (var lang in Constants.Order)
        {
            item.Add(lang, new ItemValue());
        }
        
        return item;
    }

    /// <summary>
    /// Создаёт элемент перевода на основе родительского элемента.
    /// </summary>
    /// <param name="item">Родительский элемент.</param>
    /// <param name="name">Имя (если null — item.Name + суффикс).</param>
    /// <returns>Новый элемент перевода.</returns>
    public static TranslationItem CreateFromParent(Item item, string name = null)
    {
        TranslationItem translationItem = 
            new TranslationItem { Name = name ?? item.Name + Constants.TranslationItemPostfix, _parent = item  };
        
        foreach (var lang in Constants.Order)
        {
            translationItem.Add(lang, new ItemValue());
        }
        
        return translationItem;
    }

    /// <inheritdoc />
    public new void Add(string languageName, ItemValue itemValue)
    {
        base.Add(languageName, itemValue);
        if (languageName == Constants.RussianLanguageCode)
        {
            itemValue.PropertyChanged += OnRussianValueChanged;
        }
    }

    /// <summary>Событие: пользователь вручную изменил русский текст.</summary>
    public event EventHandler RussianEditedByUser;

    /// <summary>
    /// Сохраняет последний переведённый русский текст (для отслеживания ручных правок).
    /// </summary>
    /// <param name="russian">Текст на русском.</param>
    public void SetLastTranslatedRussian(string russian) => _lastTranslatedRussian = russian ?? "";

    /// <summary>
    /// Добавляет элемент комментария с переводами по языкам.
    /// </summary>
    /// <param name="comments">Комментарии по языкам.</param>
    public void AddComment(IReadOnlyDictionary<string, string> comments)
    {
        _comment = new CommentItem(Name, comments);
    }
    
    /// <summary>
    /// Преобразует элемент перевода в обычный Item (только значения, без комментариев).
    /// </summary>
    /// <returns>Новый Item с теми же значениями.</returns>
    public Item ToItem()
    {
        var item = new Item { Name = Name };
        
        foreach (var kv in Values)
        {
            item.Add(kv.Key, new ItemValue { Value = kv.Value.Value });
        }
        
        return item;
    }

    private void OnRussianValueChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ItemValue.Value)) return;
        var current = Values.TryGetValue(Constants.RussianLanguageCode, out var rv) ? rv.Value : null;
        if (string.IsNullOrWhiteSpace(current) || current == _lastTranslatedRussian) return;
        RussianEditedByUser?.Invoke(this, EventArgs.Empty);
    }
}

/// <summary>
/// Методы расширения для Item.
/// </summary>
/// <summary>
/// Методы расширения для Item (внутренние для модуля перевода).
/// </summary>
public static class ItemTranslationExtensions
{
    /// <summary>
    /// Возвращает исходный текст для перевода согласно логике сервиса.
    /// </summary>
    public static string GetSourceTextInternal(this Item item, ITranslationService service)
    {
        var byLang = item.Values.ToDictionary(kv => kv.Key, kv => kv.Value.Value ?? "");
        return service?.GetSourceText(byLang) ?? "";
    }

    /// <summary>
    /// Возвращает языки, на которые нужно перевести (пустые значения, не в excludeLangs).
    /// </summary>
    public static IReadOnlyList<string> GetTargetLanguagesInternal(this Item item, HashSet<string> excludeLangs = null) =>
        item.Values
            .Where(v => string.IsNullOrWhiteSpace(v.Value.Value) && excludeLangs?.Contains(v.Key) != true)
            .Select(v => v.Key)
            .ToList();

    /// <summary>
    /// Применяет переводы к элементу (заполняет пустые значения).
    /// </summary>
    public static void ApplyTranslationsInternal(
        this Item item,
        IReadOnlyDictionary<string, string> translations,
        HashSet<string> excludeLangs = null)
    {
        foreach (var kv in translations)
        {
            if (excludeLangs?.Contains(kv.Key) == true) continue;
            if (item.Values.TryGetValue(kv.Key, out var iv) && string.IsNullOrWhiteSpace(iv.Value))
            {
                iv.Value = kv.Value ?? "";
            }
        }
    }

    /// <summary>
    /// Есть ли у элемента хотя бы одно непустое значение.
    /// </summary>
    public static bool HasAnyValueInternal(this Item item) =>
        item.Values.Values.Any(v => !string.IsNullOrWhiteSpace(v.Value));
}