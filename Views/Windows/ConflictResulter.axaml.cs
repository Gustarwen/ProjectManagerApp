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
        List<string> Finally = new List<string>();

        int lineInt =0;
        int firstInt = 0;
        int secondInt = 0;
        char ins1;
        char ins2;
        int insertindex1 = 0;
        int insertindex2 = 0;
        foreach (var line in info.First){Console.WriteLine(line);}
        Finally.AddRange(info.Original);
        foreach (var line in Finally)
        {
            Finall.Inlines.Add(new Run(line));
            Finall.Inlines.Add(new LineBreak());
        }
         while (lineInt < info.First.Count || lineInt < info.Second.Count || lineInt < info.Original.Count)
            {
                Console.WriteLine($"{secondInt} {firstInt} {lineInt}");
                ins2 = ' ';

                ins1 = ' ';

                if (firstInt < info.FirstDiff.Count)
                {
                    string[] thisLine = info.FirstDiff[firstInt].Split(":", 3);
                    if (thisLine.Length < 2)
                    {
                        firstInt++;
                    }
                    else
                    {
                        if ((insertindex1=int.Parse(thisLine[0])) <= lineInt)
                        {
                            ins1 = thisLine[1][0];
                            firstInt++;
                        }
                    }
                  

                }
                if (secondInt< info.SecondDiff.Count)
                {
                    string[] thisLine = info.SecondDiff[secondInt].Split(":", 3);
                    if (thisLine.Length < 2)
                    {
                        secondInt++;
                    }
                    else
                    {
                        if (int.Parse(thisLine[0]) <= lineInt)
                        {
                            ins2 = thisLine[1][0];
                            secondInt++;
                        }
                    }
                   
                }

                if (lineInt < info.First.Count)
                {

                    Button change = new Button();
                    if (ins1 == '+')
                    {
                        int index = insertindex1;
                        int index2 = lineInt;
                        change.Foreground =  Brushes.Green;
                        change.Content = info.First[lineInt];
                        change.Click += (_, _) =>
                        {
                            Console.WriteLine(insertindex1 + " " + Finally.Count);
                            Finally.Insert(index,info.First[index2]);
                            Finall.Inlines.Clear();
                            foreach (var line in Finally)
                            {
                                Finall.Inlines.Add(new Run(line));
                                Finall.Inlines.Add(new LineBreak());
                            }
                        };
                    }
                    if (ins1 == '-')
                    {
                        change.Foreground =  Brushes.Red;
                        change.Content = info.First[lineInt];
                        change.Click += (_, _) =>
                        {
                            int index = insertindex1;
                            Finally.RemoveAt(index);
                            Finall.Text = "";
                            Finall.Inlines.Clear();
                            foreach (var line in Finally)
                            {
                                Finall.Inlines.Add(new Run(line));
                                Finall.Inlines.Add(new LineBreak());
                            }
                        };
                    }
                    First.Children.Add(change);
                    
                }
                

                if (lineInt < info.Original.Count)
                {
                    Original.Inlines.Add(new Run(info.Original[lineInt]));
                    Original.Inlines.Add(new LineBreak());
                }

                if (lineInt < info.Second.Count)
                {
                    if (ins2== '+')
                    {
                        Second.Children.Add(new Button()
                        {
                            Foreground = Brushes.Green,
                            Content = info.Second[lineInt]
                        });
                    }
                    if (ins2 == '-')
                    {
                        Second.Children.Add(new Button()
                        {
                            Foreground = Brushes.Red,
                            Content = info.Second[lineInt]
                        });
                    }
                  
                }
                lineInt++;
                
            }
 
       
    
    }
}