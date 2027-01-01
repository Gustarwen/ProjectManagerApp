using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
    public List<string> File = new();
    private void Render(List<string> allChanges, Nodes.ConflictInfo info)
    {
        Finally.Children.Clear();
        foreach (var lines in allChanges)
        {
            Console.WriteLine(lines);
        }
        foreach (var var in DiffFiles.RecoveryFile(info.Original,allChanges))
        {
            NormalLine normalLine = new NormalLine();
            normalLine.change.Text = var;
            Finally.Children.Add(normalLine);
         
        }
    }
    private int InsertAndRender(int line, char action, List<string> allChanges,string content, Nodes.ConflictInfo info)
    {
        int finalLine = -1;
        for (int i =0; i <allChanges.Count; i++)
        {
            
            if (allChanges[i].Split(":").Length < 2) continue;
            int thisLine = int.Parse( allChanges[i].Split(":")[0]);
      
                if (line > thisLine)
                {
                    continue;
                }
                else
                {
                    allChanges.Insert(i,line+":"+action+":"+content);
                    finalLine = i;
                    break;
                }
            
            
           
        }

        if (finalLine == -1)
        {
            allChanges.Add(line+":"+action+":"+content);
            finalLine = allChanges.Count - 1;
        }
        Render(allChanges, info);
        return finalLine;
    }
    public ConflictResulter(Nodes.ConflictInfo info)
    {
        InitializeComponent();
     
        //in this while cycle is mistake. When there is cghange for line, that is - original will be red
        //when there is change represented by + it will be green if file, that represents it
        HashSet<int> addedDiff1 = new HashSet<int>();
        HashSet<int> addedDiff2 = new HashSet<int>();
        HashSet<int> removed = new HashSet<int>();
        int deleted = 0;
        foreach (var lines in info.FirstDiff)
        {
            Console.WriteLine(lines);
            string[] thisLine = lines.Split(':');
            if (thisLine.Length < 2) continue;
            if (thisLine[1][0] == '+') addedDiff1.Add(int.Parse(thisLine[0])+addedDiff1.Count);
            else if (thisLine[1][0] == '-')
            {
                deleted++;
                removed.Add(int.Parse(thisLine[0]));
                
            }
            
            
        }
        deleted = 0;
        foreach (var lines in info.SecondDiff)
        {
            Console.WriteLine(lines);
            string[] thisLine = lines.Split(':');
            if (thisLine.Length < 2) continue;
            if (thisLine[1][0] == '+') addedDiff2.Add(int.Parse(thisLine[0])+addedDiff2.Count);
            else if (thisLine[1][0] == '-')
            {
                deleted++;
                removed.Add(int.Parse(thisLine[0]));
            }
            
        }
        //for debuging purposes

        

        int line = 0;
            info.Changes.Clear();
            info.Changes.Add("");
            info.Changes.Add("");
        while (line < info.First.Count || line < info.Second.Count || line < info.Original.Count)
        {
            if (line < info.First.Count)
            {
                
                if (addedDiff1.Contains(line))
                {

                    AddLine thisLine = new AddLine();
                    thisLine.change.Text = info.First[line];

                    int localLine = line;
                   thisLine.Add.Click += (_, _) =>
                   {
                       if (thisLine.Added == true)
                       {
                            
                          InsertAndRender(localLine,'+',info.Changes,info.First[localLine],info);
                          Render(info.Changes,info);
                       }
                       else
                       {
                         info.Changes.Remove(localLine+":+:"+info.First[localLine]);
                           Render(info.Changes,info);
                       }
                       
                   };
                    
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
                        int localLine = line;
                        thisLine.Add.Click += (_, _) =>
                        {
                            if (thisLine.Removed == true)
                            {
                             InsertAndRender(localLine,'-',info.Changes,info.Original[localLine],info);
                                Render(info.Changes,info);
                             
                            }
                            else
                            {
                                info.Changes.Remove(info.Changes.FirstOrDefault(s=>s.StartsWith(localLine+":-:")));
                                Render(info.Changes,info);
                            }
                        };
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

                    int localLine = line;
                    thisLine.Add.Click += (_, _) =>
                    {
                        if (thisLine.Added == true)
                        {
                            
                            InsertAndRender(localLine,'+',info.Changes,info.Second[localLine],info);
                            Render(info.Changes,info);
                        }
                        else
                        {
                            info.Changes.Remove(localLine+":+:"+info.Second[localLine]);
                            Render(info.Changes,info);
                        }
                       
                    };
                    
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
            Console.WriteLine(lines);
        }

        Accept.Click += (_, _) =>
        {
            File = info.Changes;
            this.Close();
        };

    }
}