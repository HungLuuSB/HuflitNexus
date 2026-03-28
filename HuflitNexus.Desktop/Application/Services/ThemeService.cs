using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Markup.Xaml;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Styling;

namespace HuflitNexus.Desktop.Application.Services
{
    public class ThemeService
    {
        private readonly string _palettePath;
        private readonly string _modePath;
        private ResourceInclude? _activeTheme;

        public List<string> AvailablePalettes { get; } = new() 
        { 
            "Brand", 
            "Nord", 
            "TokyoNight", 
            "Catppuccin",
            "OneDark",
            "Gruvbox",
            "Solarized",
            "RosePine",
            "Monokai"
        };

        public List<string> AvailableModes { get; } = new()
        {
            "Light",
            "Dark",
            "System"
        };

        public ThemeService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            var dir = Path.Combine(appData, "HuflitNexus");
            Directory.CreateDirectory(dir);
            
            _palettePath = Path.Combine(dir, "palette.txt");
            _modePath = Path.Combine(dir, "mode.txt");
        }

        public void Initialize()
        {
            ApplyPalette(GetSavedPalette());
            ApplyMode(GetSavedMode());
        }

        public void ApplyPalette(string paletteName)
        {
            if (Avalonia.Application.Current == null) return;

            var uri = new Uri($"avares://HuflitNexus.Desktop/Themes/{paletteName}.axaml");
    
            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                try
                {
                    // Remove old
                    if (_activeTheme != null)
                    {
                        Avalonia.Application.Current.Resources.MergedDictionaries.Remove(_activeTheme);
                    }
            
                    // Create and add new - this is where it crashes if file is bad
                    _activeTheme = new ResourceInclude(uri) { Source = uri };
                    Avalonia.Application.Current.Resources.MergedDictionaries.Add(_activeTheme);
            
                    SavePalette(paletteName);
                    Console.WriteLine($"[Theme] Palette: {paletteName}");
                }
                catch (Exception ex)
                {
                    // Log the INNER exception - that's the real error
                    var inner = ex.InnerException?.Message ?? ex.Message;
                    Console.WriteLine($"[ERROR] Theme Load Failed: {inner}");
            
                    // Don't crash - revert to Brand
                    if (paletteName != "Brand")
                    {
                        Console.WriteLine("[Theme] Reverting to Brand...");
                        ApplyPalette("Brand");
                    }
                }
            });
        }

        public void ApplyMode(string modeName)
        {
            if (Avalonia.Application.Current == null) return;

            Avalonia.Threading.Dispatcher.UIThread.Post(() =>
            {
                Avalonia.Application.Current.RequestedThemeVariant = modeName switch
                {
                    "Dark" => ThemeVariant.Dark,
                    "Light" => ThemeVariant.Light,
                    "System" => ThemeVariant.Default,
                    _ => ThemeVariant.Light
                };
                
                SaveMode(modeName);
                Console.WriteLine($"[Theme] Mode: {modeName}");
            });
        }

        public string GetSavedPalette() => 
            File.Exists(_palettePath) ? File.ReadAllText(_palettePath).Trim() : "Brand";

        public string GetSavedMode() => 
            File.Exists(_modePath) ? File.ReadAllText(_modePath).Trim() : "Light";

        private void SavePalette(string name) => File.WriteAllText(_palettePath, name);
        private void SaveMode(string name) => File.WriteAllText(_modePath, name);

        private Uri GetPaletteUri(string paletteName)
        {
            return paletteName switch
            {
                "Nord" => new Uri("avares://HuflitNexus.Desktop/Themes/Nord.axaml"),
                "TokyoNight" => new Uri("avares://HuflitNexus.Desktop/Themes/TokyoNight.axaml"),
                "Cappuccino" => new Uri("avares://HuflitNexus.Desktop/Themes/Catppuccin.axaml"),
                _ => new Uri("avares://HuflitNexus.Desktop/Themes/Brand.axaml"),
            };
        }
    }
}