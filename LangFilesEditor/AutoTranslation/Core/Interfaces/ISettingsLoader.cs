namespace LangFilesEditor.AutoTranslation.Core.Interfaces;

using Services;
using LangFilesEditor.AutoTranslation.Settings.Models;

/// <summary>
/// Интерфейс загрузчика настроек и JSON-файлов сервисов.
/// </summary>
public interface ISettingsLoader // todo: доделать потом. Мне не нравится этот класс
{
    /// <summary>
    /// Загрузить настройки из стандартного пути.
    /// </summary>
    Settings LoadSettings();

    /// <summary>
    /// Загрузить список AI-сервисов из файла.
    /// </summary>
    List<AIService> LoadAIs(string filePath);

    /// <summary>
    /// Загрузить список не-AI сервисов из файла.
    /// </summary>
    List<Service> LoadServices(string filePath);

    /// <summary>
    /// Сохранить настройки в стандартный путь.
    /// </summary>
    /// <param name="settings">Настройки для сохранения.</param>
    void SaveSettings(Settings settings);
}
