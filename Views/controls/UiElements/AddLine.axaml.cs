using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ProjectManager.Views.controls.UiElements;

public partial class AddLine : UserControl
{//super

    public bool Added = false;
    public int changeLine = -1;
    public AddLine()
    {
        
        InitializeComponent();
        Add.Click += (_, _) =>
        {
            Added = !Added;
        };
    }
}