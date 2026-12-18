using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.Views.controls.UiElements;
using versionSystem;

namespace ProjectManager.Views.Windows;

public partial class GarGunNode : Window
{
    private string dirOnDestruct;
    private ProjectData data;
    private async void OpenExplorer()
    {
        var top = TopLevel.GetTopLevel(this);
        var files = await top.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions()
        {
            Title = "Pick Files to add to this node",
            AllowMultiple = true
        });
        foreach (var file in files)
        {
            Nodes.AddFiles(new(){"",file.Name});
        }
          
        
    }
     protected override void OnOpened(EventArgs exception)
    {
        base.OnOpened(exception);
        
         if (data.ProjectName == null)
         {
             Console.WriteLine("there is nothing like data");
         }
         try
         {
             
             Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",DataBaseController.Projectrepositroy.Query().Where(p=>p.Id==data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault()));
             versionSystem.Program.ProjectRoot =
                 Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",
                     DataBaseController.Projectrepositroy.Query().Where(p=>p.Id==data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault());
             
             string finalText = "";
             foreach (var commit in versionSystem.Commits.AllCommitsHistory())
             {
                 TextBlock block = new();
                 block.Text = ">";
                 Commits.Children.Add(block);
                 var transfer = new DataTransfer();
                
                 Border border = new Border()
                 {
                     ClipToBounds = true,
                     Background = Brushes.White,
                     Width = Commits.Width,
                     Height = 40,
                     Margin = new Thickness(5)
                 };
                 Grid grid = new()
                 {
                     ColumnDefinitions = new ColumnDefinitions("*,Auto")
                     
                 };
                 Button button = new()
                 {
                     VerticalAlignment = VerticalAlignment.Stretch,
                     Height = border.Height,
                 };

                
                 button.Click += (s, e) =>
                 {
                     transfer.Add(DataTransferItem.CreateText(commit));
                     var clipboard = this.Clipboard; 
                     clipboard.SetDataAsync(transfer);
                     
                 };
                
                 finalText += commit + '\n';
                 TextBlock textBlock = new TextBlock();
                 textBlock.Text = commit;
                 grid.Children.Add(textBlock);
                 Grid.SetColumn(button,1);
                 grid.Children.Add(button);
                 border.Child = grid;
                 Commits.Children.Add(border);
                 //there is all commits from actuall nodes converts to ui
                 
                 
             }
             Console.WriteLine(Commits.Children.Count);
         }
         catch (Exception e)
         {
             Console.WriteLine(e);
         }
    }
 public GarGunNode(ProjectData data)
    {
        this.data = data;
        string projectName = DataBaseController.Projectrepositroy.Query().Execute().Where(p => p.Id == data.ProjectId).FirstOrDefault().Name;

    dirOnDestruct = Directory.GetCurrentDirectory();
       Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",projectName));
       versionSystem.Program.ProjectRoot =
           Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",
               projectName);
        InitializeComponent();
                

            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",
                projectName);
        NodeView view = new NodeView(data);
        Grid.SetRow(view,1);
        Grid.SetColumnSpan(view, 2);
        Grid.SetColumn(view,0);
        Grid.Children.Add(view);
        try
        {
         
            foreach (var file in File.ReadAllLines(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "nodes", File.ReadAllText(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "WHERE")), "files"))
                    )
            {
                files files = new();
                files.FileName.Text = file;
               
          
                
              
                Files.Children.Add(files);
            }

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
        }


        Add.Click += (a, v) => OpenExplorer();
    }
}