using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using ProjectManager.DataTemplates;
using versionSystem;

namespace ProjectManager.Views;

public partial class NodeView : UserControl
{
    
    private void CreateCommit(string data)
    {
        string CurrentDictionary = Directory.GetCurrentDirectory();
        Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",data));
        versionSystem.Program.ProjectRoot =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager", data);
        versionSystem.Commits.CreateCommit(new[] { "", "randomName" });
        Directory.SetCurrentDirectory(CurrentDictionary);
        
        
        
    }

    private void CloseNode(string data)
    {
        string CurrentDictionary = Directory.GetCurrentDirectory();
        Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager", data));
        versionSystem.Nodes.CloseNode(data);
        Directory.SetCurrentDirectory(CurrentDictionary);
    }
    private async void AddFiles(string data)
    {
        string CurrentDictionary = Directory.GetCurrentDirectory();
        Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",data));
        var top = TopLevel.GetTopLevel(this);
       var thisFiles = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions());
       foreach (var file in thisFiles)
       {
           versionSystem.Nodes.AddFiles(new(){"",file.Path.ToString() });
           
       }
      
        
        CreateCommit(data);
        
        Directory.SetCurrentDirectory(CurrentDictionary);
        
        var files = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions()
        {
            Title = "Pick Files to add to this node",
            AllowMultiple = true
        });
        foreach (var file in files)
        {
            Nodes.AddFiles(new(){"",file.Name});
            
        }
        
        
    }

    
    public NodeView(ProjectData data)
    {
        string projectName = DataBaseController.Projectrepositroy.Query().Where(p => p.Id == data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault();
        Nodes.CreateNode(new []{"",data.Name});
        InitializeComponent();
        Close.Click += (a, v) =>
        {
            CloseNode(projectName);
        };
        File.Click += (a, v) =>
        {
            AddFiles(projectName);
        };
        Create.Click += (a, v) =>
        {
            CreateCommit(projectName);
        };


    }
}