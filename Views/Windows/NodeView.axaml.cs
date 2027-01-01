using System;
using System.Collections.Generic;
using Avalonia.Threading;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.Views.Windows;
using Spectre.Console;
using Svg;
using versionSystem;
using System.Threading.Tasks;
using Avalonia.Controls.Documents;
using Task = System.Threading.Tasks.Task;

namespace ProjectManager.Views;

public partial class NodeView : UserControl
{
    private string ProjectName;
    private string DirectoryFromStart;
    



    private async System.Threading.Tasks.Task RunWithLoading(Action work)
    {
        var window = this.FindAncestorOfType<GarGunNode>();
        if (window == null || window.loadingLoader.IsVisible) return;

        window.loadingLoader.IsVisible = true;
        try
        {
            await System.Threading.Tasks.Task.Run(work);
            window.OnUpdate();
        }
        catch (Exception ex) { Console.WriteLine(ex); }
        finally { window.loadingLoader.IsVisible = false; }
    }

    private async void AddFile(object? sender, RoutedEventArgs e)
    {
        var top = TopLevel.GetTopLevel(this);
        if (top == null) return;

        var folders = await top.StorageProvider.OpenFolderPickerAsync(
            new FolderPickerOpenOptions { Title = "Add File To Node", AllowMultiple = true });
        if (folders.Count == 0) return;

        await RunWithLoading(() =>
        {
            foreach (var folder in folders)
            {
                var path = folder.TryGetLocalPath();
                if (path != null) Nodes.AddFiles(new() { "", path });
            }
        });
    }



    public async System.Threading.Tasks.Task <List<string>> UiInfo(Nodes.ConflictInfo info)
    {
        List<string> newFile = new();
        
      
        Dispatcher.InvokeAsync(async ()=>
        {
            Console.WriteLine(info.FirstDiff.Count);
            foreach (var file in info.SecondDiff)
            {
                Console.WriteLine(file);
            }

            try
            {
                var resulter = new ConflictResulter(info);
                Console.WriteLine("super duper");
                await resulter.ShowDialog(this.FindAncestorOfType<Window>());
                return resulter.File;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            return new();
        });
        
        
        newFile.AddRange(info.FirstDiff);
        return newFile;
    }
    public NodeView(ProjectData data)
    {
        ProjectName = DataBaseController.Projectrepositroy.Query().Where(p=>p.Id == data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault();

        if (!Nodes.IsNodeExists(data.Name)) return;
       InitializeComponent();
       DateTime time =  DateTime.Now;
       DirectoryFromStart = Directory.GetCurrentDirectory();
       File.Click += AddFile;
       Create.Click += async (_, _) =>
           await RunWithLoading(() => Commits.CreateCommit(new[] { "", "random" }));
       Close.Click += async (_, _) =>
           
           await RunWithLoading(() =>
           {
               Nodes.CloseNode(data.Name,UiInfo);
           });
       
       Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager", ProjectName));
       RollBack.Click += async (_, _) =>
       {
           await RunWithLoading(() => Commits.RollBack());
       };

       CloseWindow.Click += (_, _) =>
       {
           var window = this.FindAncestorOfType<GarGunNode>();
           window.Close();
       };
       
    }

    ~NodeView()
    {
        Directory.SetCurrentDirectory(DirectoryFromStart);
        
    }
}