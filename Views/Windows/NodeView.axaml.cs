using System;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using ProjectManager.DataTemplates;
using Svg;
using versionSystem;

namespace ProjectManager.Views;

public partial class NodeView : UserControl
{
    private string ProjectName;
    private string DirectoryFromStart;
    

    private async void AddFile(object? sender, RoutedEventArgs e)
    {
        var top = TopLevel.GetTopLevel(this);
        if (top == null) return;
        var folders = await top.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions()
        {
            Title = "Add File To Node",
            AllowMultiple = true
        });
        foreach (var folder in folders)
        {
            Nodes.AddFiles(new(){"",Path.GetRelativePath(Directory.GetCurrentDirectory(),folder.Path.AbsolutePath)});
            
        }
        
    
    }

    private void CreateCommit()
    {
        Commits.CreateCommit(new[] { "", "random" });
        
        
    }

    private void CloseNode(string name)
    {
        Nodes.CloseNode(name);
    }
    public NodeView(ProjectData data)
    {
        ProjectName = DataBaseController.Projectrepositroy.Query().Where(p=>p.Id == data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault();

        if (!Nodes.IsNodeExists(data.Name)) return;
       InitializeComponent();
       
       DirectoryFromStart = Directory.GetCurrentDirectory();
       
       string createDirectory =Directory.GetCurrentDirectory();
       File.Click += (a, v) =>
       {
           AddFile(a, v);
       };
       Create.Click += (a, v) =>
       {
            CreateCommit();
       };
       Close.Click += (a, v) =>
       {
            CloseNode(data.Name);
       };
       Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager", ProjectName));
        
    }

    ~NodeView()
    {
        Directory.SetCurrentDirectory(DirectoryFromStart);
        
    }
}