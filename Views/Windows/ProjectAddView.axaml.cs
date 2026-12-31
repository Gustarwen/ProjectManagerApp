using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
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
            if (!Directory.Exists(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ProjectManager")))
            {
                Directory.CreateDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "ProjectManager"));
            }
            if (ProjectName.Text == null || DeadLineDate.SelectedDate == null) return;
            string actuallpath = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager"));

            Project project = new Project()
            {
                Name = ProjectName.Text,
                Date =  DeadLineDate.SelectedDate,
                ProjectPath =  PathToProject,
                Finished = false
            };
            if (project.ProjectPath == null) project.ProjectPath = versionSystem.Program.ProjectRoot;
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
           
           
            Directory.CreateDirectory(Path.Combine(versionSystem.Program.ProjectRoot,projectData.Name));
            Console.WriteLine(Path.Combine(versionSystem.Program.ProjectRoot,projectData.Name));
            Directory.SetCurrentDirectory(Path.Combine(versionSystem.Program.ProjectRoot,projectData.Name));
            
            versionSystem.Program.ProjectRoot =  Path.Combine(versionSystem.Program.ProjectRoot,projectData.Name);
            //there i initialize porject
            
            if(project.ProjectPath == null) versionSystem.Program.InitializeProject(Path.Combine(versionSystem.Program.ProjectRoot,projectData.Name));
            else versionSystem.Program.InitializeProject(project.ProjectPath);
            versionSystem.Nodes.GoOnNodeWithoutRecovery(projectData.Name);
            Directory.SetCurrentDirectory(actuallpath);
 
            Console.WriteLine("projekt byl pridan");
           view.InitializeProjects();
           view.InitializeTasks();
           
           

            this.Close();
        };
        Picker.Click += async (a, v) =>
        {
            var files =  await this.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions()
            {
                Title = "Pick folder to manage",
                AllowMultiple = true
       
            });
            if (files.FirstOrDefault() != null)
            {
                PathToManage.Text = files.FirstOrDefault().Path.AbsolutePath.ToString();
                PathToProject = files.FirstOrDefault().Path.AbsolutePath.ToString();

            }
             };

    }
}