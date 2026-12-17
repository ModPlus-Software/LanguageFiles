namespace LangFilesEditor.Extensions.PluginsInteractions.UI;

using System.Collections.ObjectModel;
using Core.Abstractions;
using Services;
using Models;
using ModPlusAPI.Mvvm;

/// <summary>
/// ViewModel окна «Module из кода».
/// </summary>
internal sealed class CreateModuleFromCodeVM : ObservableObject
{
    private string _moduleName = string.Empty;
    private string _sourceDirectory = string.Empty;
    private Domain _selectedDomain;
    private bool _syncingModuleName;
    
    /// <summary>
    /// Создаёт VM с данными из host.
    /// </summary>
    /// <param name="host">Host API редактора.</param>
    /// <param name="suggestedModuleName">Начальное имя module в форме.</param>
    public CreateModuleFromCodeVM(IExtensionHost host, string suggestedModuleName)
    {
        Host = host;
        Domains = host.Domains;
        _selectedDomain = host.Session.SelectedDomain ?? Domains.FirstOrDefault();
        ModuleName = suggestedModuleName;
        
        foreach (var attributeName in ModuleAttributeCatalog.AllAttributeNames)
        {
            AttributeFields.Add(new ModuleAttributeFieldVM(attributeName));
        }
        
        SyncDefaultLocalName();
    }
    
    /// <summary>
    /// Host редактора.
    /// </summary>
    public IExtensionHost Host { get; }
    
    /// <summary>
    /// Доступные domain.
    /// </summary>
    public ObservableCollection<Domain> Domains { get; }
    
    /// <summary>
    /// Выбранный domain.
    /// </summary>
    public Domain SelectedDomain
    {
        get => _selectedDomain;
        set
        {
            if (ReferenceEquals(_selectedDomain, value))
            {
                return;
            }
            
            _selectedDomain = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Имя module (узел XML).
    /// </summary>
    public string ModuleName
    {
        get => _moduleName;
        set
        {
            if (_moduleName == value)
            {
                return;
            }
            
            _moduleName = value;
            OnPropertyChanged();
            SyncDefaultLocalName();
        }
    }
    
    /// <summary>
    /// Папка с исходниками плагина.
    /// </summary>
    public string SourceDirectory
    {
        get => _sourceDirectory;
        set
        {
            if (_sourceDirectory == value)
            {
                return;
            }
            
            _sourceDirectory = value;
            OnPropertyChanged();
        }
    }
    
    /// <summary>
    /// Поля metadata module.
    /// </summary>
    public ObservableCollection<ModuleAttributeFieldVM> AttributeFields { get; } = [];
    
    /// <summary>
    /// Заполненные атрибуты для сохранения.
    /// </summary>
    /// <returns>Словарь «имя атрибута → значение» для непустых полей формы.</returns>
    public IReadOnlyDictionary<string, string> GetFilledAttributes()
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        
        foreach (var field in AttributeFields)
        {
            if (string.IsNullOrWhiteSpace(field.Value))
            {
                continue;
            }
            
            result[field.Name] = field.Value.Trim();
        }
        
        return result;
    }
    
    private void SyncDefaultLocalName()
    {
        if (_syncingModuleName || string.IsNullOrWhiteSpace(ModuleName))
        {
            return;
        }
        
        var localName = AttributeFields.FirstOrDefault(f =>
            string.Equals(f.Name, "LocalName", StringComparison.OrdinalIgnoreCase));
        
        if (localName == null || !string.IsNullOrWhiteSpace(localName.Value))
        {
            return;
        }
        
        _syncingModuleName = true;
        localName.Value = ModuleName.Trim();
        _syncingModuleName = false;
    }
}

/// <summary>
/// Одно поле metadata module.
/// </summary>
internal sealed class ModuleAttributeFieldVM : ObservableObject
{
    private string _value = string.Empty;
    
    /// <summary>
    /// Создаёт поле с указанным именем атрибута.
    /// </summary>
    /// <param name="name">Имя XML-атрибута metadata module.</param>
    public ModuleAttributeFieldVM(string name) => Name = name;
    
    /// <summary>
    /// Имя XML-атрибута.
    /// </summary>
    public string Name { get; }
    
    /// <summary>
    /// Значение атрибута.
    /// </summary>
    public string Value
    {
        get => _value;
        set
        {
            if (_value == value)
            {
                return;
            }
            
            _value = value;
            OnPropertyChanged();
        }
    }
}