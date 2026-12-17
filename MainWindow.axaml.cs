using System;
using System.IO;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace AmazingLinux;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void InstallGameButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var gameInstallPath = GameInstallPathTextBox.Text;
        if (string.IsNullOrWhiteSpace(gameInstallPath))
        {
            WriteLog("Game install path is empty.", LogLevel.Warning);
            return;
        }

        if (!Directory.Exists(gameInstallPath))
        {
            WriteLog($"Game install path '{gameInstallPath}' does not exist.", LogLevel.Error);
            return;
        }

        // Perform the installation logic here
        WriteLog($"Installing game to '{gameInstallPath}'...", LogLevel.Info);
    }

    private async void BrowseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var storage = this.StorageProvider;
        var folders = await storage.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select a folder",
            AllowMultiple = false
        });
        var folder = folders[0];
        if (folder != null)
        {
            GameInstallPathTextBox.Text = folder.Path.LocalPath;
        }
        else
        {
            WriteLog("No folder selected / missing.", LogLevel.Warning);
        }
    }

    enum LogLevel
    {
        Info,
        Warning,
        Error
    }

    private void WriteLog(string message, LogLevel level = LogLevel.Info)
    {
        string logLevel = level switch
        {
            LogLevel.Info => "[INFO]:",
            LogLevel.Warning => "[WARNING]:",
            LogLevel.Error => "[ERROR]:",
            _ => "[UNKNOWN]:"
        };
        LogsTextBox.Text += "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "]" + logLevel + " " + message + "\n";
    }

    private void LogsTextBox_TextChanged(object? sender, Avalonia.Controls.TextChangedEventArgs e)
    {
        LogsTextBox.CaretIndex = LogsTextBox.Text.Length;
    }
}