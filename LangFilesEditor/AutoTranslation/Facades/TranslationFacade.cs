using LangFilesEditor.AutoTranslation.Core.Interfaces;
using LangFilesEditor.AutoTranslation.Core.Models;
using SettingsModels = LangFilesEditor.AutoTranslation.Settings.Models;

namespace LangFilesEditor.AutoTranslation.Facades;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Services;
using Structure;

/// <summary>
/// Фасад перевода: публичный API для MainContext и UI. Делегирует логику оркестратору.
/// </summary>
public class TranslationFacade
{
    private readonly TranslationOrchestrator _orchestrator;
    private readonly ITranslationService _service;
    private readonly SettingsModels.Settings _settings;

    /// <summary>
    /// Создаёт фасад перевода с указанными зависимостями.
    /// </summary>
    /// <param name="orchestrator">Оркестратор перевода.</param>
    /// <param name="service">Сервис перевода.</param>
    /// <param name="settings">Настройки.</param>
    public TranslationFacade(TranslationOrchestrator orchestrator, ITranslationService service, SettingsModels.Settings settings)
    {
        _orchestrator = orchestrator;
        _service = service;
        _settings = settings;
        ExchangeRateStore.RateLoaded += OnExchangeRateLoaded;
        _ = ExchangeRateStore.LoadUsdToRubRateAsync();
    }
    
    /// <summary>
    /// Применяет ожидающие элементы перевода к узлу сессии.
    /// </summary>
    /// <param name="session">Сессия перевода.</param>
    public void ApplyPendingItemsToNode(TranslationSession session)
    {
        if (session?.Node == null) return;
        throw new NotImplementedException(); // todo: доделать — применить session.PendingItems к session.Node.
    }

    /// <summary>
    /// Переводит текст на целевой язык в рамках сессии.
    /// </summary>
    /// <param name="session">Сессия перевода.</param>
    /// <param name="text">Исходный текст.</param>
    /// <param name="targetLanguage">Код целевого языка.</param>
    /// <returns>Переведённый текст.</returns>
    public async Task<string> TranslateAsync(TranslationSession session, string text, string targetLanguage) =>
        await _service.Translate(text, targetLanguage, session.WithComments, session.CancellationToken);


    /// <summary>Перевести PendingItems сессии (окно перевода).</summary>
    public async Task TranslatePendingItemsAsync(TranslationSession session) =>
        await _orchestrator.TranslateItemsAsync(session);

    /// <summary>Перевести всю Node.</summary>
    public async Task TranslateNodeAsync(TranslationSession session) => await _orchestrator.TranslateAsync(session);

    /// <summary>Перевести один Item.</summary>
    public async Task TranslateItemAsync(TranslationSession session, Item item) =>
        await _orchestrator.TranslateAsync(session, item);

    
    
    
    /// <summary>Список всех сервисов (AI + не-AI) для выбора в UI.</summary>
    public IEnumerable<Service> GetServices() =>
        _settings.AiServices.Cast<Service>().Concat(_settings.Services); // todo: это странно

    /// <summary>Текущий выбранный сервис перевода.</summary>
    public Service GetCurrentService() => _settings.CurrentService as Service;

    /// <summary>Установить текущий сервис перевода.</summary>
    public void SetCurrentService(Service service) => _settings.CurrentService = service; // todo: чёт мне кажется, что это можно апо-другому сделать. Получше

    /// <summary>Установить API-ключ текущего сервиса.</summary>
    public void SetApiKey(string apiKey)
    {
        if (_service != null)
            _service.ApiKey = apiKey ?? "";
    }

    /// <summary>Поддерживает ли текущий сервис перевод с комментариями.</summary>
    public bool SupportsTranslationComments() => _settings.CurrentService?.SupportsTranslationComments == true; // todo: непонятно как-то. И словно содержит в себе логику таким образом. Settings должен возвращать однозначный ответ. А не вот это вот

    /// <summary>Выбранная модель (для AI-сервиса).</summary>
    public ModelInfo GetCurrentModelChoice()
    {
        if (_service is not AIService aiService)
        {
            return null;
        }
        
        if (aiService.Models == null || string.IsNullOrEmpty(aiService.CurrentModel)) 
        {
            return null;
        }

        return aiService.Models.FirstOrDefault(
            m => string.Equals(m.Name, aiService.CurrentModel, StringComparison.Ordinal));
    }

    /// <summary>Установить выбранную модель.</summary>
    public void SetCurrentModel(ModelInfo model)
    {
        if (_service is not AIService aiService)
        {
            return;
        }
        
        aiService.CurrentModel = model.Name;
    }

    /// <summary>Получить биндинг клавиш для быстрого перевода слова.</summary>
    public SettingsModels.KeyBinding GetQuickWordTranslationKeyBinding() => _settings.QuickWordTranslationKeyBinding;

    /// <summary>Получить биндинг клавиш для быстрого перевода элемента.</summary>
    public SettingsModels.KeyBinding GetQuickItemTranslationKeyBinding() => _settings.QuickItemTranslationKeyBinding;

    /// <summary>Получить биндинг клавиш для быстрого перевода узла.</summary>
    public SettingsModels.KeyBinding GetQuickNodeTranslationKeyBinding() => _settings.QuickNodeTranslationKeyBinding;

    /// <summary>Установить биндинг клавиш для быстрого перевода слова.</summary>
    public void SetQuickWordTranslationKeyBinding(SettingsModels.KeyBinding keyBinding) => _settings.QuickWordTranslationKeyBinding = keyBinding;

    /// <summary>Установить биндинг клавиш для быстрого перевода элемента.</summary>
    public void SetQuickItemTranslationKeyBinding(SettingsModels.KeyBinding keyBinding) => _settings.QuickItemTranslationKeyBinding = keyBinding;

    /// <summary>Установить биндинг клавиш для быстрого перевода узла.</summary>
    public void SetQuickNodeTranslationKeyBinding(SettingsModels.KeyBinding keyBinding) => _settings.QuickNodeTranslationKeyBinding = keyBinding;

    /// <summary>Сохранить настройки.</summary>
    public void SaveSettings() => _settings.Save();

    private void OnExchangeRateLoaded(object sender, EventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            if (_service is AIService s)
                s.OnExchangeRatesLoaded();
        });
    }
}