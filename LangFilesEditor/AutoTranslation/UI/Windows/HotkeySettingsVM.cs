using System.ComponentModel;
using System.Runtime.CompilerServices;
using LangFilesEditor.AutoTranslation.Facades;
using LangFilesEditor.AutoTranslation.Settings.Models;

namespace LangFilesEditor.AutoTranslation.UI.Windows;

public class HotkeySettingsVM : INotifyPropertyChanged
{
    private readonly TranslationFacade _facade;

    private KeyBinding _quickWordTranslationKeyBinding;
    private KeyBinding _quickItemTranslationKeyBinding;
    private KeyBinding _quickNodeTranslationKeyBinding;

    public HotkeySettingsVM(TranslationFacade facade)
    {
        _facade = facade ?? throw new ArgumentNullException(nameof(facade));
        
        _quickWordTranslationKeyBinding = _facade.GetQuickWordTranslationKeyBinding();
        _quickItemTranslationKeyBinding = _facade.GetQuickItemTranslationKeyBinding();
        _quickNodeTranslationKeyBinding = _facade.GetQuickNodeTranslationKeyBinding();
    }

    public string QuickWordTranslationDisplay
    {
        get => GetDisplay(_quickWordTranslationKeyBinding);
        set => SetBinding(ref _quickWordTranslationKeyBinding, value, nameof(QuickWordTranslationDisplay));
    }

    public string QuickItemTranslationDisplay
    {
        get => GetDisplay(_quickItemTranslationKeyBinding);
        set => SetBinding(ref _quickItemTranslationKeyBinding, value, nameof(QuickItemTranslationDisplay));
    }

    public string QuickNodeTranslationDisplay
    {
        get => GetDisplay(_quickNodeTranslationKeyBinding);
        set => SetBinding(ref _quickNodeTranslationKeyBinding, value, nameof(QuickNodeTranslationDisplay));
    }

    private string GetDisplay(KeyBinding binding)
    {
        if (string.IsNullOrEmpty(binding.Key)) return string.Empty;
        return string.IsNullOrEmpty(binding.Modifier) ? binding.Key : $"{binding.Modifier}+{binding.Key}";
    }

    private void SetBinding(ref KeyBinding binding, string display, string propertyName)
    {
        if (string.IsNullOrEmpty(display))
        {
            binding = new KeyBinding(string.Empty, string.Empty);
        }
        else
        {
            var parts = display.Split('+');
            if (parts.Length > 1)
            {
                binding = new KeyBinding(parts[^1], string.Join("+", parts[..^1]));
            }
            else
            {
                binding = new KeyBinding(parts[0], string.Empty);
            }
        }
        OnPropertyChanged(propertyName);
    }

    public void Save()
    {
        _facade.SetQuickWordTranslationKeyBinding(_quickWordTranslationKeyBinding);
        _facade.SetQuickItemTranslationKeyBinding(_quickItemTranslationKeyBinding);
        _facade.SetQuickNodeTranslationKeyBinding(_quickNodeTranslationKeyBinding);
        _facade.SaveSettings();
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
