namespace LangFilesEditor.AutoTranslation.Settings.Models;

public struct KeyBinding (string key, string modifier) // todo: нужно сделать путь до настроек для этой штуки
{
    public string Key { get; set; } = key;
    public string Modifier { get; set; } = modifier;
}