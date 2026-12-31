using System.ComponentModel.DataAnnotations;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Markup.Xaml;

namespace ProjectManager.Views;

public partial class TasksView : UserControl
{
    public bool all = true;
    public bool issues = false;
    public bool milestones = false;
    public bool inprogress = false;

    public TasksView()
    {
        InitializeComponent();
        AddButton.Click += (e, v) =>
        {
            Window dialog = new ProjectAddDialogView();
            dialog.Show();
        };
        All.Click += (_,_) => { all = !all; };
        Milestones.Click+= (_, _) =>
            {
                milestones = !milestones;
            }
        ;
        Issues.Click+= (_, _) =>
            {
                issues = !issues;
            }
            ;
        InProgress.Click += (_, _) =>
        {
            inprogress = !inprogress;
        };
    }
}