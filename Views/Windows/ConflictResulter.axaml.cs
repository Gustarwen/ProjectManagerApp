using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel.__Internals;
using Durable.ConcurrencyConflictResolvers;
using versionSystem;

namespace ProjectManager.Views.Windows;

public partial class ConflictResulter : Window
{
    public ConflictResulter(Nodes.ConflictInfo info)
    {
        InitializeComponent();
        List<string> FinallDiff = new List<string>(); 
        List<string> FinallFile = info.Original;
        int FirstDiff = 1;
        int SecondDiff = 1;
        int line = 0;
        char ins1 = ' ';
        char ins2 = ' ';
        //in this while cycle is mistake. When there is change for line, that is - original will be red
        //when there is change represented by + it will be green if file, that represents it
        while (line<info.Original.Count||line<info.First.Count||line<info.SecondDiff.Count)
        {
            ins2 = ' ';
            ins1 = ' ';
            if (FirstDiff < info.FirstDiff.Count)
            {
                string[] thisLine = info.FirstDiff[FirstDiff].Split(':');
                if (thisLine.Length < 2)
                {
                    FirstDiff++;
                    continue;
                }

                if (int.Parse(thisLine[0]) <= line)
                {
                    ins1 = thisLine[1][0];
                    FirstDiff++;
                }



            }

            if (SecondDiff < info.SecondDiff.Count)
            {
                string[] thisLine = info.SecondDiff[SecondDiff].Split(':');
                
                if (thisLine.Length < 2)
                {
                    SecondDiff++;
                    
                    continue;
                }
                if (int.Parse(thisLine[0]) <= line)
                {
                    ins2 = thisLine[1][0];
                    Console.WriteLine(thisLine[0] +" "+ thisLine[1][0]);
                    SecondDiff++;
                    
                    
                }
     
            }

            if (line < info.First.Count)
            {
                Run thisLine = new Run(info.First[line]);
                if (ins1 == '+')
                {
                    thisLine.Foreground = Brushes.White;
                    thisLine.Background = Brushes.DarkGreen;
                    
                }
                
                
                First.Inlines.Add(thisLine);
                First.Inlines.Add(new LineBreak());
                
               
               
            }
            if (line < info.Second.Count)
            {
                Run thisLine = new Run(info.Second[line]);
                if (ins1 == '+')
                {
                    thisLine.Foreground = Brushes.White;
                    thisLine.Background = Brushes.DarkGreen;
                    
                }

              
                Second.Inlines.Add(thisLine);
                Second.Inlines.Add(new LineBreak());
                
               
               
            }

            if (line < info.Original.Count)
            {
                Run thisLine = new Run(info.Original[line]);
                if (ins1 == '-'||ins2 == '-')
                {
                    thisLine.Foreground = Brushes.White;
                    thisLine.Background = Brushes.DarkRed;
                }
                Original.Inlines.Add(thisLine);
                Original.Inlines.Add(new LineBreak());
            }
            
            line++;
            
        }

    }
}