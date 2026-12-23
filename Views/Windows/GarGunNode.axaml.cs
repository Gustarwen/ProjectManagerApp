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
    public static GarGunNode OpenDialog_Click(ProjectData data)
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
        dialog.Show();
        return dialog;
    }

    public void OnUpdate()
    {
        try
        {
            Files.Children.Clear();
            Commits.Children.Clear();
            foreach (var file in File.ReadAllLines(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "nodes", File.ReadAllText(Path.Combine(versionSystem.Program.ProjectRoot, ".PMVS", "WHERE")), "files")))
            {
                files files = new(getIcon(file));
                files.FileName.Text = file;
                Files.Children.Add(files);
            }

            foreach (var commit in versionSystem.Commits.AllCommitsHistory())
            {
                commits files = new();
                files.FileName.Text = commit;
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