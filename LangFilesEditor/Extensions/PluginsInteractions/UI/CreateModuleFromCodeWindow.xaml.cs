namespace LangFilesEditor.Extensions.PluginsInteractions.UI;

using System.Windows;
using Core.Abstractions;
using Helpers;
using Services;
using Microsoft.Win32;

/// <summary>
/// Окно создания module из исходников плагина.
/// </summary>
public partial class CreateModuleFromCodeWindow
{
    private readonly CreateModuleFromCodeVM _viewModel;
    
    /// <summary>
    /// Создаёт окно с host API редактора.
    /// </summary>
    /// <param name="host">Host API редактора.</param>
    /// <param name="suggestedModuleName">Предлагаемое имя module (например, имя выбранного module).</param>
    public CreateModuleFromCodeWindow(IExtensionHost host, string suggestedModuleName = "")
    {
        InitializeComponent();
        _viewModel = new CreateModuleFromCodeVM(host, suggestedModuleName);
        DataContext = _viewModel;
    }
    
    private void BrowseFolderClick(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Папка с исходниками плагина",
        };
        
        if (dialog.ShowDialog() == true)
        {
            _viewModel.SourceDirectory = dialog.FolderName;
        }
    }
    
    private void CreateClick(object sender, RoutedEventArgs e)
    {
        var result = new ModuleFromSourceApplier().Apply(
            _viewModel.Host,
            _viewModel.SelectedDomain,
            _viewModel.ModuleName,
            _viewModel.SourceDirectory,
            _viewModel.GetFilledAttributes());
        
        if (!result.Success)
        {
            MessageBox.Show(this, result.Message, "Module из кода", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        
        MessageBox.Show(this, result.Message, "Module из кода", MessageBoxButton.OK, MessageBoxImage.Information);
        DialogResult = true;
        Close();
    }
    
    private void CancelClick(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}