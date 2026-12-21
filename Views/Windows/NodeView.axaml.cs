using System;
using System.IO;
using System.Linq;
using System.Threading;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.Views.Windows;
using Spectre.Console;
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
       DateTime time =  DateTime.Now;
       DirectoryFromStart = Directory.GetCurrentDirectory();
       File.Click += (a, v) =>
       {
           AddFile(a, v);
           var garGunNode =  this.FindAncestorOfType<GarGunNode>();
           if (garGunNode!=null)
           {
               garGunNode.OnUpdate();
           }
           else
           {
               Console.WriteLine("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
           }
       };
       Create.Click += (a, v) =>
       {
           Console.WriteLine(DateTime.Now - time < TimeSpan.FromMilliseconds(1));
           if (DateTime.Now - time < TimeSpan.FromSeconds(10)) return;
            CreateCommit();
            var garGunNode =  this.FindAncestorOfType<GarGunNode>();
            if (garGunNode!=null)
            {
                garGunNode.OnUpdate();
            }
            else
            {
                Console.WriteLine("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            }
            time = DateTime.Now;
       };
       Close.Click += (a, v) =>
       {
            CloseNode(data.Name);
            var garGunNode =  this.FindAncestorOfType<GarGunNode>();
            if (garGunNode!=null)
            {
                garGunNode.OnUpdate();
            }
            else
            {
                Console.WriteLine("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
            }
       };
       Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager", ProjectName));
        
    }

    ~NodeView()
    {
        Directory.SetCurrentDirectory(DirectoryFromStart);
        
    }
}