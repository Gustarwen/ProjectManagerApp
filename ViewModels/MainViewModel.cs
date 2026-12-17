using System;
using System.IO;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProjectManager.DataTemplates;
using ProjectManager.Views;

namespace ProjectManager.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private string normalDir;
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
    
    [ObservableProperty]private  homeTestViewModel _home = new ();
    [ObservableProperty]private  QaAViewModel _qaa = new();
    [ObservableProperty]private  GarGunControllerViewModel _gargun = new();
   
    [ObservableProperty] private ViewModelBase _currentPage;

    public MainViewModel()
    {
        normalDir = Directory.GetCurrentDirectory();
        CurrentPage = _home;
        
    }

    [RelayCommand]
    private void GoToHome()
    {
        Directory.SetCurrentDirectory(normalDir);
        CurrentPage = _home;
    }
    [RelayCommand]
    private void GoToGarGun()
    {
        Directory.SetCurrentDirectory(normalDir);
        CurrentPage = _gargun;
    }



    [RelayCommand]
    private void GoToQaA()
    {
        Directory.SetCurrentDirectory(normalDir);
        CurrentPage = _qaa;
    }
    

    [RelayCommand]
    private void OpenSettingDialog(Window? parentWindow)
    {
        var dialog = new SettingsView();
        dialog.DataContext = new SettingViewModel();

        if (parentWindow != null)
        {
            dialog.ShowDialog<bool>(parentWindow);
        }
    }

    [RelayCommand]
    private void GoToProjectBoard(Project project)
    {
        CurrentPage = new ProjectBoardViewModel(project);
    }
}
