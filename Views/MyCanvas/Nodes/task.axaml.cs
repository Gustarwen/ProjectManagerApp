
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Controls.Utils;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.ViewModels;
using ProjectManager.Views.Windows;
using Task = System.Threading.Tasks.Task;

namespace ProjectManager.Views;

public partial class task : UserControl
{
    private async Task ShowWarningAsync(Action work)
    {
        Warning warning = new();
        var window = this.FindAncestorOfType<CanvasNodesView>();
        window.Loader.IsVisible = true;
        bool CanIDoAction = await warning.ShowWarningDialog(this.FindAncestorOfType<Window>());
        if(CanIDoAction) await Task.Run(work);
        window.Loader.IsVisible = false;
        return;
    }
    public static readonly List<task> tasks = new ();
    public ProjectData data;

    private async System.Threading.Tasks.Task LoadTask(Action task)
    {
        var window = this.FindAncestorOfType<CanvasNodesView>();
        window.Loader.IsVisible = true;
        try
        {

            await System.Threading.Tasks.Task.Run(task);

        }
        catch (Exception e)
        {
            
        }
        finally
        {
            window.Loader.IsVisible = false;
        }
    }
    public task(ProjectData Data)
    {
     
        InitializeComponent();
        taskViewModel viewmodel = new taskViewModel();
        Accept.Command = viewmodel.AcceptCommand;
        Accept.CommandParameter = viewmodel;
        Accept.CommandParameter = Data;
      
        viewmodel.Finished = Data.Finished;
        NodeTransformation.Click += async (a, v) =>
        {
            string dir = Directory.GetCurrentDirectory();
            await ShowWarningAsync(() =>
            { 
                Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",DataBaseController.Projectrepositroy.Query().Where(p=>p.Id==data.ProjectId).Execute().Select(p=>p.Name).FirstOrDefault()));
                versionSystem.Program.ProjectRoot = Directory.GetCurrentDirectory();
                versionSystem.Nodes.CreateNode(new[] { "", data.Name });
            });

                Console.WriteLine("Super");
                Directory.SetCurrentDirectory(dir);
                
        };
        
        DataContext = viewmodel;
        data = Data;
        MarkMilestone.Command = viewmodel.MarkAsMilestoneCommand;
        MarkMilestone.CommandParameter = Data;
        MarkAsIssue.Command = viewmodel.MarkAsIssueCommand;
        MarkAsIssue.CommandParameter = Data;
        Interactor.PointerPressed += async (a,v) =>
        {
            var point = v.GetCurrentPoint(Interactor);

            if (v.Properties.IsLeftButtonPressed)
            {
                string current = Directory.GetCurrentDirectory(); 
                
               await LoadTask(() => {
                    Project project = DataBaseController.Projectrepositroy.Query().Execute()
                        .Where(p => p.Id == Data.ProjectId).FirstOrDefault();
                    Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",project.Name));
                    versionSystem.Nodes.GoOnNodeWithoutRecovery(data.Name);
                   
                });
                GarGunNode node =  GarGunNode.OpenDialog_Click(data,this.FindAncestorOfType<Window>());
                if (node == null) return;
              
                node.Closed += (s, e) => {Directory.SetCurrentDirectory(current); };

       
            }
            
        };
    }
    ~task()
    {
        task.tasks.Remove(this);
    }
}