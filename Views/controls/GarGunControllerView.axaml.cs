using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Platform;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.Views.controls.UiElements;
using SkiaSharp;
using versionSystem;

namespace ProjectManager.Views;

public partial class GarGunControllerView : UserControl
{
    private Window rootWindow;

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
    
    

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs exception)
    {
        base.OnAttachedToVisualTree(exception);
         rootWindow = this.FindAncestorOfType<Window>();
         try
         {
             
             if (rootWindow == null)
             {
                 Console.WriteLine("Couldn't find Window");
                
             }
            
            
        
             string finalText = "";

             foreach (var commit in versionSystem.Commits.AllCommitsHistory())
             {
                 TextBlock block = new();
                 block.Text = ">";
                 Commits.Children.Add(block);
                 var data = new DataTransfer();
                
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
                     data.Add(DataTransferItem.CreateText(commit));
                     var clipboard = rootWindow.Clipboard; 
                     clipboard.SetDataAsync(data);
                     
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

    public string dirOnDestruct; 
    public GarGunControllerView(ProjectManager.DataTemplates.ProjectData project)
    {
        dirOnDestruct = Directory.GetCurrentDirectory();

        
        InitializeComponent();
        //tady přidej files, ktere jsou handlovane pomoci GarGun a commits, logicky sem přidej i možnost přidávat a ubírat files...
        
        Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",project.ProjectName));
        NodeView view = new NodeView(project);
        Grid.SetRow(view,1);
        Grid.SetColumnSpan(view, 2);
        Grid.SetColumn(view,0);
        Grid.Children.Add(view);
        try
        {
         
            foreach (var file in File.ReadAllLines(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "nodes",
                         File.ReadAllText(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "WHERE")), "files"))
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

        
        Add.Click +=(a,v)=> OpenExplorer();
        
    }

    ~GarGunControllerView()
    {
        Directory.SetCurrentDirectory(dirOnDestruct);

    }
}