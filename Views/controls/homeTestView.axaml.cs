using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.VisualTree;
using ProjectManager.DataTemplates;
using ProjectManager.ViewModels;
using ProjectManager.Views.Windows;

namespace ProjectManager.Views;

public partial class homeTestView : UserControl
{
      public void InitializeTasks()
    {
        TasksView.TaskPanel.Children.Clear();
        var filtered = DataBaseController.Taskrepository.Query().Execute()
            .Where(t => TasksView.all
                        || (TasksView.milestones && t.Type == 'M')
                        || (TasksView.issues && t.Type == 'I')
                        || (TasksView.inprogress && t.Type == 'N'))
            .Take(4);
        foreach (var task in filtered)
        {
            
            if (TasksView.TaskPanel.Children.Count <= 4)
            {
                TaskCardView taskRepresenter = new();
                taskRepresenter.Name.Text = task.Name;
                taskRepresenter.Finished.IsChecked = task.Finished;
                
            
                
            TasksView.TaskPanel.Children.Add(taskRepresenter);
                
            }
        }
    }
    public void InitializeProjects()
    {
        ProjectPanels.Children.Clear();
        HomeViewModel viewmodel = new HomeViewModel();
        foreach (var project in DataBaseController.Projectrepositroy.Query().Execute())
        {
            ProjectCardView projecrRepresenter = new ProjectCardView(project.Id,project.Name,project.ProjectBitmap);

            Viewbox box = new Viewbox();
            box.MaxHeight = 200;
            box.MaxWidth = 200;
            box.Child = projecrRepresenter;
            ProjectPanels.Children.Add(box);

            projecrRepresenter.Delete.Click +=(i,v)=>
            {
                string thisPath = Directory.GetCurrentDirectory();
                Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",project.Name));
                versionSystem.Program.Remove();
                Directory.SetCurrentDirectory("..");
                Directory.Delete(project.Name,true);
                Directory.SetCurrentDirectory(thisPath);
                DataBaseController.Projectrepositroy.Delete(project);
                foreach (var task in DataBaseController.Taskrepository.Query().Where(p=>p.ProjectId==project.Id).Execute())
                {
                    DataBaseController.Taskrepository.Delete(task);
                }
                InitializeProjects();
                InitializeTasks();

            };
        }
    }
    public homeTestView()
    {
        InitializeComponent();
        InitializeProjects();
        InitializeTasks();
        TasksView.All.Click += (i, v) =>
        {
            InitializeTasks();
        };
        TasksView.Issues.Click += (i, v) =>
        {
            InitializeTasks();
        };
        TasksView.Milestones.Click += (i, v) =>
        {
            InitializeTasks();
        };
        TasksView.InProgress.Click += (i, v) =>
        {
            InitializeTasks();
        };
        switch (DateTime.Now.Hour)
        {
           case <5: welcome.Text = "Good Night"; break;
            case <12: welcome.Text = "Good Morning"; break;
            case <18: welcome.Text = "Good Afternoon"; break;
            default: welcome.Text = "Good Evening"; break;
        }
       
        projectAdd.Click += (a, v) =>
        {
        
            
                MainWindow mainWindow = this.FindAncestorOfType<MainWindow>();
                Window dialog = new ProjectAddView(this);
                dialog.ShowDialog(mainWindow);
            
            
                //tady vytvor novy dialog
            };
     
    }
}