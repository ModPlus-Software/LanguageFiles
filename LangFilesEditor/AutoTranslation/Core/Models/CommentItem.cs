namespace LangFilesEditor.AutoTranslation.Core.Models;

using Utils;
using Structure;

/// <summary>
/// Элемент комментария к переводу. Связан с родительским Item по имени.
/// </summary>
public class CommentItem : Item
{
    /// <summary>Имя родительского элемента, к которому относится комментарий.</summary>
    public string ParentItemName { get; }

    /// <summary>
    /// Создаёт элемент комментария.
    /// </summary>
    /// <param name="parentItemName">Имя родительского элемента.</param>
    /// <param name="comments">Комментарии по языкам.</param>
    public CommentItem(string parentItemName, IReadOnlyDictionary<string, string> comments)
    {
        ParentItemName = parentItemName ?? "";
        Name = $"<Comment<{ParentItemName}>>";

        foreach (var lang in Constants.Order)
        {
            var comment = GetCommentForLang(comments, lang);
            Add(lang, new ItemValue { Value = comment });
        }
    }

    /// <summary>
    /// Обновляет комментарии по языкам.
    /// </summary>
    /// <param name="comments">Новые комментарии по языкам.</param>
    public void UpdateComments(IReadOnlyDictionary<string, string> comments)
    {
        foreach (var lang in Constants.Order)
        {
            var comment = GetCommentForLang(comments, lang);
            if (Values.TryGetValue(lang, out var iv))
            {
                iv.Value = comment;
                continue;
            }
            Add(lang, new ItemValue { Value = comment });
        }
    }

    private static string GetCommentForLang(IReadOnlyDictionary<string, string> comments, string lang)
    {
        if (comments == null) return "";
        return comments.TryGetValue(lang, out var c) ? (c ?? "") : "";
    }
}