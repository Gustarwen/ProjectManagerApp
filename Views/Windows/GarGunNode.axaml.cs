using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using MimeMapping;
using ProjectManager.DataTemplates;
using ProjectManager.Views.controls.UiElements;
using versionSystem;

namespace ProjectManager.Views.Windows;

public partial class GarGunNode : Window
{
    public static GarGunNode dialog;
    private string dirOnDestruct;
    private ProjectData data;

    public static string getIcon(string file)
    {
        string type = MimeTypes.GetMimeType(file);
        return type switch
        {
            _ when type.StartsWith("audio/") => "avares://ProjectManager/Assets/audio-lines.svg",
            _ when type.StartsWith("image/") => "avares://ProjectManager/Assets/images.svg",
            _ when type.StartsWith("text/") => "avares://ProjectManager/Assets/file-text.svg",
            _ when type.StartsWith("video/") => "avares://ProjectManager/Assets/video.svg",
            _ => "avares://ProjectManager/Assets/binary.svg"
        };

    }
    public static GarGunNode OpenDialog_Click(ProjectData data, Window owner)
    {
        Console.WriteLine(dialog==null);
        if (dialog != null)
        {
            Console.WriteLine("unique message");
            dialog.Close();   // jen ho přenese do popředí
        }
        dialog = new GarGunNode(data);
        
        dialog.Closed += (_, _) =>
        {
            dialog = null; };
        dialog.ShowDialog(owner);
        return dialog;
    }

    public void OnUpdate()
    {
        try
        {
            Files.Children.Clear();
            Commits.Children.Clear();
            int i = 0;
            
            foreach (var file in File.ReadAllLines(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "nodes", File.ReadAllText(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "WHERE")), "files")))
            {
                files files = new(getIcon(file));
                if (i == 0) files.FileBorder.Background = Brush.Parse("#e0f2fe");
                i++;
                files.FileName.Text = file;
                files.FileName.FontSize = 10;
                files.FileName.Foreground = Brush.Parse("#1c1917");
                
                Files.Children.Add(files);
            }

            i = 0;
            
            
            foreach (var commit in versionSystem.Commits.AllCommitsHistory())
            {
                commits files = new();
                if (i == 0) files.CommitBorder.Background = Brush.Parse("#e0f2fe");
                i++;
                
                files.FileName.Text = commit;
                files.FileName.FontSize = 15;
                files.FileName.Foreground = Brush.Parse("#1c1917");
                string commitMessage = File.ReadLines(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "commits", commit)).ElementAt(1);
                files.CommitMessage.Text = commitMessage;
                files.CommitMessage.FontSize = 10;
                files.CommitMessage.Foreground = Brush.Parse("#78716c");
                Commits.Children.Add(files);
                
            }
            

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
       versionSystem.Program.ProjectRoot = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager", projectName);
        InitializeComponent();
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager", projectName);
        NodeView view = new NodeView(data);
        Grid.SetRow(view,0);
        Grid.SetColumnSpan(view, 2);
        Grid.SetColumn(view,0);
        Grid.Children.Add(view);
       OnUpdate();
       
    }

    ~GarGunNode()
    {
        Console.WriteLine("hello");
        Directory.SetCurrentDirectory(dirOnDestruct);
        dialog = null;
        
    }
}