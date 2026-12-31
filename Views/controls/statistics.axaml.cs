using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ProjectManager.Views;

public partial class statistics : UserControl
{
    public void ReRender(int issues, int milestones, int normal)
    {
        IssueText.Text = $"Issues: {issues}";
        MilestoneText.Text = $"Milestones: {milestones}";
        TaskText.Text = $"Tasks: {normal}";
    }
    public statistics()
    {
        InitializeComponent();
    }
}