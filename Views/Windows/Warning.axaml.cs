using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace ProjectManager.Views;

public partial class Warning : Window
{
    private bool Ok = false;
    public async Task<bool> ShowWarningDialog(Window root)
    {
        await this.ShowDialog(root);
        return Ok;
        
        
        
    }
    
    public Warning()
    {
        InitializeComponent();
        Oks.Click += (_, _) =>
        {
            Ok = true;
            this.Close();
        };
        Cancel.Click += (_, _) =>
        {
            Ok = false;
            this.Close();
        };
    }
    
}