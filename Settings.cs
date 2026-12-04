using System;
using System.IO;
using System.Text.Json;
using System.Diagnostics;
using Microsoft.Win32;

namespace SpotOverlay;

internal sealed class Settings
{
    private static readonly string DirectoryPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData
            ),
            "SpotOverlay"
        );

    private static readonly string FilePath =
        Path.Combine(
            DirectoryPath,
            "settings.json"
        );

    public double? Left { get; set; }
    public double? Top { get; set; }

    public double IdleOpacity { get; set; } = 0.10;
    public double ActiveOpacity { get; set; } = 1.00;

    public bool AutoStart { get; set; } = true;

    public static Settings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                return JsonSerializer.Deserialize<Settings>(
                    File.ReadAllText(FilePath)
                ) ?? new Settings();
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }

        return new Settings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(DirectoryPath);

            File.WriteAllText(
                FilePath,
                JsonSerializer.Serialize(
                    this,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    }
                )
            );
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }

    public void ApplyAutoStart()
    {
        try
        {
            string? executable = Environment.ProcessPath;

            if (string.IsNullOrWhiteSpace(executable))
                return;

            // Do not register temporary development builds.
            string installedExecutable =
                Path.Combine(
                    DirectoryPath,
                    "SpotOverlay.exe"
                );

            if (!string.Equals(
                executable,
                installedExecutable,
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            using var key =
                Registry.CurrentUser.CreateSubKey(
                    @"Software\Microsoft\Windows\CurrentVersion\Run"
                );

            if (AutoStart)
            {
                key?.SetValue(
                    "SpotOverlay",
                    $"\"{executable}\""
                );
            }
            else
            {
                key?.DeleteValue(
                    "SpotOverlay",
                    false
                );
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.Message);
        }
    }
}
