using System.Windows;
using MacroRecorder.ViewModels;
using Microsoft.Win32;
using System.Globalization;

namespace MacroRecorder;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;

        MessageBox.Show("Внимание! Программа перехватывает ввод. Запускайте только свои сценарии.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void BtnRecord_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.StartRecording();
    }

    private async void BtnPlay_Click(object sender, RoutedEventArgs e)
    {
        if (CmbSpeed.SelectedItem is System.Windows.Controls.ComboBoxItem item)
        {
            _viewModel.PlaybackSpeed = double.Parse(item.Content.ToString()!, CultureInfo.InvariantCulture);
        }

        await _viewModel.StartPlaybackAsync();
    }

    private void BtnStop_Click(object sender, RoutedEventArgs e)
    {
        _viewModel.StopRecording();
        _viewModel.StopPlayback();
    }

    private void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog { Filter = "JSON files (*.json)|*.json", DefaultExt = ".json" };
        if (dialog.ShowDialog() == true) _viewModel.SaveScript(dialog.FileName);
    }

    private void BtnLoad_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog { Filter = "JSON files (*.json)|*.json" };
        if (dialog.ShowDialog() == true) _viewModel.LoadScript(dialog.FileName);
    }
}