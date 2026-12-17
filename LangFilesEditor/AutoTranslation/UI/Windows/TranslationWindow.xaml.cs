using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Xml;
using LangFilesEditor.AutoTranslation.Utils;

namespace LangFilesEditor.AutoTranslation.UI.Windows;

/// <summary>
/// Окно перевода: ввод текста, выбор сервиса, перевод и применение к узлу.
/// </summary>
public partial class TranslationWindow
{
    private readonly HashSet<DataGrid> _buildedDataGrids = [];
    private WindowsManager _windowsManager;

    /// <summary>
    /// Создаёт окно перевода.
    /// </summary>
    public TranslationWindow(WindowsManager windowsManager)
    {
        _windowsManager = windowsManager;
        InitializeComponent();
        InitBrowser();
    }

    private void DgItems_OnLoaded(object sender, RoutedEventArgs e)
    {
        BuildColumns((DataGrid)sender);
    }

    private void BuildColumns(DataGrid dataGrid)
    {
        if (!_buildedDataGrids.Add(dataGrid))
        {
            return;
        }
        foreach (var languageName in Constants.Order)
        {
            dataGrid.Columns.Add(new DataGridTemplateColumn
            {
                Header = GetColumnHeader(languageName),
                CellTemplate = GetDataTemplateForStringCell(dataGrid, $"Values[{languageName}].Value"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });
        }
    }

    private static DataTemplate GetDataTemplateForStringCell(DataGrid dataGrid, string bindingPath)
    {
        var dataTemplate = (DataTemplate)dataGrid.Resources["ItemValueCellTemplate"];
        var xaml = XamlWriter.Save(dataTemplate!);
        xaml = xaml.Replace(
            "{DynamicResource PLACEHOLDER}",
            "{Binding Path=" + bindingPath + ", Mode=TwoWay, UpdateSourceTrigger=PropertyChanged}");

        using var stringReader = new StringReader(xaml);
        using var xmlReader = XmlReader.Create(stringReader);
        return (DataTemplate)XamlReader.Load(xmlReader);
    }

    private static string GetColumnHeader(string languageName)
    {
        return $"{new CultureInfo(languageName).DisplayName}\n{languageName}";
    }

    private void HotkeySettings_OnClick(object sender, RoutedEventArgs e)
    {
        // _windowsManager.ShowHotkeySettings();
    }
    
    private async void InitBrowser()
    {
        try
        {
            await Browser.EnsureCoreWebView2Async();
            Browser.CoreWebView2.Navigate("https://chat.openai.com");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка инициализации браузера: {ex.Message}", "WebView2 Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}