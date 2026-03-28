using System.Collections.Generic;
using HuflitNexus.Desktop.Application.Services;

namespace HuflitNexus.Desktop.Presentation.ViewModels;

public class SettingsViewModel : ViewModelBase
{
    private readonly ThemeService _themeService;
    
    public List<string> AvailableModes { get; } = new() 
    { 
        "Light", "Dark", "System" 
    };
    
    public List<string> AvailablePalettes => _themeService.AvailablePalettes;

    private string _selectedMode;
    public string SelectedMode
    {
        get => _selectedMode;
        set
        {
            if (SetProperty(ref _selectedMode, value))
            {
                _themeService.ApplyMode(value);
            }
        }
    }

    private string _selectedPalette;
    public string SelectedPalette
    {
        get => _selectedPalette;
        set
        {
            if (SetProperty(ref _selectedPalette, value))
            {
                _themeService.ApplyPalette(value);
            }
        }
    }

    public SettingsViewModel(ThemeService themeService)
    {
        _themeService = themeService;
        _selectedMode = themeService.GetSavedMode();
        _selectedPalette = themeService.GetSavedPalette();
    }
    
    
}