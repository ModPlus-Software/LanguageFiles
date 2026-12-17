namespace LangFilesEditor.AutoTranslation.Utils;

using System.Text.RegularExpressions;
using Structure;

/// <summary>
/// Утилиты для генерации имён элементов (Item1, Item2, ...).
/// </summary>
public static class ItemNameUtils
{
    /// <summary>
    /// Генерирует следующее имя (Item1→Item2, Item2→Item3 и т.д.).
    /// </summary>
    /// <param name="previousItem">Предыдущий элемент (его Name используется).</param>
    /// <returns>Следующее имя или пустая строка, если previousItem == null.</returns>
    public static string GetNextName(Item previousItem) =>
        previousItem == null ? string.Empty : GetNextName(previousItem.Name);

    private static string GetNextName(string previousItemName)
    {
        if (string.IsNullOrEmpty(previousItemName))
        {
            return string.Empty;
        }
        
        var match = Regex.Match(previousItemName, @"\d+$");
        
        if (match.Success)
        {
            return Regex.Replace(
                previousItemName,
                @"\d+$", 
                (int.Parse(match.Value) + 1).ToString());
        }
        
        return previousItemName + "1";
    }
}