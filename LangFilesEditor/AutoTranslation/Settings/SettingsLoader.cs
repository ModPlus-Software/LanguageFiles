namespace LangFilesEditor.AutoTranslation.Settings;

using System.IO;
using Services;
using Models;
using System.Text.Json;
using Microsoft.Win32;
using Core.Interfaces;
using LangFilesEditor.AutoTranslation.Core.Models;
using Utils;

/// <summary>
/// Загрузка настроек и JSON-файлов сервисов.
/// </summary>
public class SettingsLoader : ISettingsLoader
{
    /// <inheritdoc />
    public Settings LoadSettings()
    {
        if (!File.Exists(Constants.SavesStandardPath))
        {
            return null;
        }
        try
        {
            var json = File.ReadAllText(Constants.SavesStandardPath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var settings = JsonSerializer.Deserialize<Settings>(json, options);
            if (settings == null) return null;

            var settingsDir = Path.GetDirectoryName(Constants.SavesStandardPath) ?? "";
            if (string.IsNullOrEmpty(settings.SavedServicesSettingsFilePath))
                settings.SavedServicesSettingsFilePath = settingsDir;
            return settings;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    /// <inheritdoc />
    public List<AIService> LoadAIs(string filePath)
    {
        filePath = Path.Combine(filePath, "AIs.json");
        if (!File.Exists(filePath))
        {
            return null;
        }
        
        var json = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new ModelInfoListConverter() }
        };
        var list = JsonSerializer.Deserialize<List<AIService>>(json, options);
        foreach (var ai in list ?? [])
        {
            if (string.IsNullOrEmpty(ai.CurrentModel) && ai.Models.Count > 0)
            {
                ai.CurrentModel = ai.Models[0].Name;
            }
        }
        return list;
    }

    /// <inheritdoc />
    public List<Service> LoadServices(string filePath)
    {
        filePath = Path.Combine(filePath, "Services.json");
        if (!File.Exists(filePath))
        {
            return null;
        }
        
        var json = File.ReadAllText(filePath);
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        return JsonSerializer.Deserialize<List<Service>>(json, options);
    }

    /// <inheritdoc />
    public void SaveSettings(Settings settings)
    {
        if (settings == null)
            return;

        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
        var json = JsonSerializer.Serialize(settings, options);
        var dir = Path.GetDirectoryName(Constants.SavesStandardPath);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
        File.WriteAllText(Constants.SavesStandardPath, json);
    }

    public string PickServicesFolder()
    {
        // todo: событием нужно перенести в ui
        var initialDir = Constants.SavesFolderPath;
        if (!Directory.Exists(initialDir))
            initialDir = Path.GetDirectoryName(Constants.SavesStandardPath) ?? initialDir;

        var dialog = new OpenFolderDialog
        {
            Title = "Выберите папку с JSON-файлами сервисов",
            InitialDirectory = initialDir
        };
        return dialog.ShowDialog() == true ? dialog.FolderName : null;
    }
}