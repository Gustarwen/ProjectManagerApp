
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using ProjectManager.DataTemplates;
using ProjectManager.ViewModels;
using ProjectManager.Views.Windows;

namespace ProjectManager.Views;

public partial class task : UserControl
{
    public static readonly List<task> tasks = new ();
    public ProjectData data;
    public task(ProjectData Data)
    {
     
        InitializeComponent();
        taskViewModel viewmodel = new taskViewModel();
        Accept.Command = viewmodel.AcceptCommand;
        Accept.CommandParameter = viewmodel;
        Accept.CommandParameter = Data;
      
        viewmodel.Finished = Data.Finished;
        NodeTransformation.Click += (a, v) =>
        {
            versionSystem.Nodes.CreateNode(new []{"",data.Name});
        };
        
        DataContext = viewmodel;
        data = Data;
        MarkMilestone.Command = viewmodel.MarkAsMilestoneCommand;
        MarkMilestone.CommandParameter = Data;
        MarkAsIssue.Command = viewmodel.MarkAsIssueCommand;
        MarkAsIssue.CommandParameter = Data;
        Interactor.PointerPressed += (a,v) =>
        {
            var point = v.GetCurrentPoint(Interactor);

            if (v.Properties.IsLeftButtonPressed)
            {
                Project project = DataBaseController.Projectrepositroy.Query().Execute()
                    .Where(p => p.Id == Data.ProjectId).FirstOrDefault();
                Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ProjectManager",project.Name));
                versionSystem.Nodes.CreateNode(new []{"",data.Name});
                GarGunNode node =  GarGunNode.OpenDialog_Click(data);
                string current = Directory.GetCurrentDirectory(); 
                
                node.Closed += (s, e) => {Directory.SetCurrentDirectory(current);};
                node.Show();
       
            }
        };
    }
    ~task()
    {
        task.tasks.Remove(this);
    }
}