using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ProjectManager.DataTemplates;

namespace ProjectManager.Views.Windows;


//for those who will read this text... i created this part in midnight (correctly 11:54 PM) i know...i am not a graphic...so pls...ui wouldnt look better
public partial class ProjectAddView : Window
{
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        ProjectName.Focus();
    }

    private string PathToProject = null;
    
    public ProjectAddView(homeTestView view)
    {
        InitializeComponent();
      
        ProjectName.Focus();
        Close.Click += (a, v) =>
        {
            this.Close();
        };
        Button.Click += (e, v) =>
        {
            if (ProjectName.Text == null || DeadLineDate.SelectedDate == null) return;
      
            Project project = new Project()
            {
                Name = ProjectName.Text,
                Date =  DeadLineDate.SelectedDate,
                ProjectPath =  PathToProject,
                Finished = false
            };
            Project withid =DataBaseController.Projectrepositroy.Create(project);
            
            ProjectData projectData = new ()
            {
                ProjectId = withid.Id,
                Name = ProjectName.Text,
                Date = DeadLineDate.SelectedDate,
                Finished = false
                
            };
            
            
            MainProjectData mainprojectData = new MainProjectData(projectData);
            DataBaseController.Taskrepository.Create(projectData);
            if (!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ProjectManager")))
            {
                Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ProjectManager"));
            }
            string actuallpath = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager"));
            
            Directory.CreateDirectory(projectData.Name);
            Console.WriteLine(projectData.Name);
            Directory.SetCurrentDirectory(projectData.Name);
            //there i initialize porject
            versionSystem.Program.InitializeProject();
            versionSystem.Nodes.CreateNode(new []{"",projectData.Name});
            Directory.SetCurrentDirectory(actuallpath);
 
            Console.WriteLine("projekt byl pridan");
           view.InitializeProjects();
           view.InitializeTasks();
           
           

            this.Close();
        };

    }
}