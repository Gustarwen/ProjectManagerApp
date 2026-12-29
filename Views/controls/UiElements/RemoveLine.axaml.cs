using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ProjectManager.Views.controls.UiElements;

public partial class RemoveLine : UserControl
{
    public bool Removed = false;
    public int changeLine = -1;
    public RemoveLine()
    {
        InitializeComponent();
        Add.Click += (_, _) =>
        {
            Removed = !Removed;
        };
    }
}