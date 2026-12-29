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
using ProjectManager.Views.controls.UiElements;
using versionSystem;

namespace ProjectManager.Views.Windows;

public partial class ConflictResulter : Window
{
    public ConflictResulter(Nodes.ConflictInfo info)
    {
        InitializeComponent();
     
        //in this while cycle is mistake. When there is change for line, that is - original will be red
        //when there is change represented by + it will be green if file, that represents it
        HashSet<int> addedDiff1 = new HashSet<int>();
        HashSet<int> addedDiff2 = new HashSet<int>();
        HashSet<int> removed = new HashSet<int>();
        int deleted = 0;
        foreach (var lines in info.FirstDiff)
        {
            string[] thisLine = lines.Split(':');
            if (thisLine.Length < 2) continue;
            if (thisLine[1][0] == '+') addedDiff1.Add(int.Parse(thisLine[0])+addedDiff1.Count-deleted);
            else if (thisLine[1][0] == '-')
            {
                deleted++;
                removed.Add(int.Parse(thisLine[0]));
            }
            
        }
        deleted = 0;
        foreach (var lines in info.SecondDiff)
        {
            string[] thisLine = lines.Split(':');
            if (thisLine.Length < 2) continue;
            if (thisLine[1][0] == '+') addedDiff2.Add(int.Parse(thisLine[0])+addedDiff2.Count-deleted);
            else if (thisLine[1][0] == '-')
            {
                deleted++;
                removed.Add(int.Parse(thisLine[0]));
            }
            
        }

        int line = 0;
        while (line < info.First.Count || line < info.Second.Count || line < info.Original.Count)
        {
            if (line < info.First.Count)
            {
                
                if (addedDiff1.Contains(line))
                {

                    AddLine thisLine = new AddLine();
                    thisLine.change.Text = info.First[line];
                   
                    
                    First.Children.Add(thisLine);
                }
                else
                {
                    NormalLine thisLine = new NormalLine();
                    thisLine.change.Text = info.First[line];
                    First.Children.Add(thisLine);
                }
          
            }

            if (line < info.Original.Count)
            {
                
                    if (removed.Contains(line))
                    {
                        RemoveLine thisLine = new RemoveLine();
                        thisLine.change.Text = info.Original[line];
                        Original.Children.Add(thisLine);
                    }
                    else
                    {
                        NormalLine thisLine = new NormalLine();
                        thisLine.change.Text = info.Original[line];
                        Original.Children.Add(thisLine);
                    }
                    
                
            }

            if (line < info.Second.Count)
            {
                if (addedDiff2.Contains(line))
                {

                    AddLine thisLine = new AddLine();
                    thisLine.change.Text = info.Second[line];
                   
                    
                    Second.Children.Add(thisLine);
                }
                else
                {
                    NormalLine thisLine = new NormalLine();
                    thisLine.change.Text = info.Second[line];
                    Second.Children.Add(thisLine);
                }
            }
            line++;
        }

        foreach (var lines in info.Original)
        {
            NormalLine thisLine = new NormalLine();
            thisLine.change.Text = lines;
            Finally.Children.Add(thisLine);
        }
        

    }
}