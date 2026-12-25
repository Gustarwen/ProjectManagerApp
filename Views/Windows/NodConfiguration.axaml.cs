using System;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Markup.Xaml;
using ProjectManager.DataTemplates;
using ProjectManager.ViewModels;
using versionSystem;

namespace ProjectManager.Views;

public partial class NodConfiguration : Window
{
    public void pressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
        {
            return;
        }
        if (e.ClickCount == 2)
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        else
            BeginMoveDrag(e);
    }
    public NodConfiguration(ProjectData selectedTask,CanvasNodesView nodesview)
    {
        InitializeComponent();
       
        Accept.Click += (a, p) =>
        {
           
            var informations = DataContext as CanvasNodesViewModel;
            if (MyDatePicker.SelectedDate == null||NameBox.Text == null) return;
            ProjectData data = new ProjectData();
            data.Type = 'N';
            data.deadLine =(DateTimeOffset)MyDatePicker.SelectedDate;
            data.ProjectId = selectedTask.ProjectId;
            data.start =DateTime.Now;
            data.Name = NameBox.Text;
            data.Date = MyDatePicker.SelectedDate;
            data.Id = selectedTask.Id;
            string actuallPath = Directory.GetCurrentDirectory();
            Directory.SetCurrentDirectory(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"ProjectManager",DataBaseController.Projectrepositroy.Query().Where(p=>p.Id == selectedTask.ProjectId).Execute().Select(p=>p.Name).ToList().FirstOrDefault()));
            Nodes.CreateNode(new []{"",selectedTask.Name});
            string parent = DataBaseController.Taskrepository.Query().Where(p => p.Id == selectedTask.ParentId)
                .Execute().ToList().Select(p => p.Name).FirstOrDefault();
            
            versionSystem.Nodes.CreateNode(new []{"",});
            
            versionSystem.Nodes.CreateNode(new []{"",NameBox.Text});
            
         
          
            informations.OnClicked(data);
            nodesview.MapCanvas.Children.Clear();
            nodesview.onUpdate();
            this.Close();
        };

        Close.Click += (a, p) =>
        {
            this.Close();
        };
    }
}