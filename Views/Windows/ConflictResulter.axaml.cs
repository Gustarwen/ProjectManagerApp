using System;
using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using versionSystem;

namespace ProjectManager.Views.Windows;

public partial class ConflictResulter : Window
{
    public ConflictResulter(Nodes.ConflictInfo info)
    {
        InitializeComponent();
        First.Text = "";
        foreach (var first in info.FirstDiff)
        {
            string[] line = first.Split(":", 3);
            if (line.Length < 2 || line[1].Length == 0) continue;
            Console.WriteLine(line[1][0]);
            if (line[1][0] == '+')
            {
                First.Inlines.Add(new Run(first)
                {
                    Foreground = Brushes.Green
                });
            }
            if (line[1][0] == '-')
            {
                First.Inlines.Add(new Run(first)
                {
                    Foreground = Brushes.Red
                });
            }
          
           
            First.Inlines.Add(new LineBreak());
        }

        foreach (var original in info.Original)
        {
            Original.Inlines.Add(new Run(original));
            Original.Inlines.Add(new LineBreak());
        }

        foreach (var second in info.SecondDiff)
        {
            string[] line = second.Split(":", 3);
            if (line.Length < 2 || line[1].Length == 0) continue;
            Console.WriteLine(line[1][0]);
            if (line[1][0] == '+')
            {
                Second.Inlines.Add(new Run(second)
                {
                    Foreground = Brushes.Green
                });
            }
            if (line[1][0] == '-')
            {
                Second.Inlines.Add(new Run(second)
                {
                    Foreground = Brushes.Red
                });
            }
          
           
            Second.Inlines.Add(new LineBreak());
        }
 
       
    
    }
}