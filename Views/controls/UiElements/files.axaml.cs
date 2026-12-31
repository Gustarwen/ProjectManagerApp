using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Svg.Skia;
using Svg.Model;

namespace ProjectManager.Views.controls.UiElements;

public partial class files : UserControl
{
    public files(string pathToImage)
    {
        InitializeComponent();
        var parameters = new SvgParameters(null, "* { stroke: #2563eb; }");

        var image = new SvgImage
        {
            Source = SvgSource.Load(pathToImage, null, parameters)
        };

        ImageOfFile.Source = image;
        


    }

}
