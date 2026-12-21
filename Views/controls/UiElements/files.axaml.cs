using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Svg.Skia;

namespace ProjectManager.Views.controls.UiElements;

public partial class files : UserControl
{
    public files(string pathToImage)
    {
        InitializeComponent();
        var source = new SvgSource(new Uri(pathToImage));

        ImageOfFile.Source = new SvgImage()
        {
        
            
            Source =  SvgSource.Load(pathToImage)   
            
                
        };


    }

}
