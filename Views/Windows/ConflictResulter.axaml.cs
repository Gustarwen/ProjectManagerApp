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
        foreach (var first in info.FirstDiff)
        {
            string[] line = first.Split(":", 3);
            if (line.Length < 2 || line[1].Length == 0) continue;
            Console.WriteLine(line[1][0]);
            if (line[1][0] == '+')
            {
                First.Children.Add(new Button()
                {
                    Foreground = Brushes.Green,
                    Content = first
                });
            }
            if (line[1][0] == '-')
            {
                First.Children.Add(new Button()
                {
                    Foreground = Brushes.Red,
                   Content = first
                });
            }
          
            
        }

        foreach (var original in info.Original)
        {
            Original.Inlines.Add(new Run(original));
        }

        foreach (var second in info.SecondDiff)
        {
            string[] line = second.Split(":", 3);
            if (line.Length < 2 || line[1].Length == 0) continue;
            Console.WriteLine(line[1][0]);
            if (line[1][0] == '+')
            {
                Second.Children.Add(new Button()
                {
                    Foreground = Brushes.Green,
                    Content = second
                });
            }
            if (line[1][0] == '-')
            {
                Second.Children.Add(new Button()
                {
                    Foreground = Brushes.Red,
                    Content = second
                });
            }
            
        }

        int origin =0;
        int diff1 = 0;
        int diff2 = 0;
        
        while (origin<info.Original.Count ||  diff1<info.FirstDiff.Count || diff2<info.SecondDiff.Count)
        {
            break;

            if (origin < info.Original.Count)
            {
                string [] thisLine = info.Original[origin].Split(":",3);
               
                if(thisLine.Length<2)continue;
                if (int.Parse(thisLine[0])<=origin)
                {
                    
                    Console.WriteLine(info.Original[origin]);
                    
                    
                }
            }
            if (diff1 < info.FirstDiff.Count)
            {
                
            }
            if (diff2 < info.SecondDiff.Count)
            {
                
            }
        }
 
       
    
    }
}