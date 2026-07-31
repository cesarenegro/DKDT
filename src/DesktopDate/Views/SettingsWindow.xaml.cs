using System.Windows;
using DesktopDate.Models;
using DesktopDate.ViewModels;

namespace DesktopDate.Views;

public partial class SettingsWindow : Window
{
    private readonly AppSettings _originalSettings;
    private readonly SettingsViewModel _viewModel;

    public SettingsWindow(SettingsViewModel viewModel, AppSettings originalSettings)
    {
        InitializeComponent();
        _viewModel = viewModel;
        _originalSettings = originalSettings.Clone();
        DataContext = _viewModel;
    }

    public event EventHandler<AppSettings>? SaveRequested;
    public event EventHandler? EditPositionRequested;
    public event EventHandler? ResetRequested;
    public event EventHandler<AppSettings>? CancelRestoreRequested;

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        SaveRequested?.Invoke(this, _viewModel.BuildSettings());
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        CancelRestoreRequested?.Invoke(this, _originalSettings.Clone());
        DialogResult = false;
        Close();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        var response = System.Windows.MessageBox.Show(this, "Reset all settings to the default DesktopDate values?", "Reset Settings", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (response == MessageBoxResult.Yes)
        {
            ResetRequested?.Invoke(this, EventArgs.Empty);
        }
    }

    private void EditPosition_Click(object sender, RoutedEventArgs e)
    {
        EditPositionRequested?.Invoke(this, EventArgs.Empty);
    }
}
