    using System.Reflection.Metadata.Ecma335;
    using System.Security.Cryptography;
    using System.Text;
    using Microsoft.VisualBasic.CompilerServices;
    using Spectre.Console;

    namespace versionSystem;

    public class Nodes
    {
        public static void AddFiles(List<string> path)
        {

           
            Program.CopyDirectory(File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")), path[1],
                Path.Combine(Program.ProjectRoot, ".PMVS", "objects"));
        }
        
            
        public static void CloseNode(string nodeName, Func<Nodes.ConflictInfo,Task<List<string>>> TerminalApplication =null)
        {
          
            string path = Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeName))));
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Could not find node " + path);
                return;
            }
            foreach (var node in Directory.GetDirectories(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes")))
            {
                
                string parent = "";
                
                if (File.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", node, "PARNT")))
                {
                    parent = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", node, "PARNT"));
                    if (parent == Path.GetFileName(path))
                    {
                        if (!File.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", node, "closed")))
                        {
                            return;
                        }
                         
                        
                    }
                }
                
            }
            

            List<string> indexOfCommits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeName))),"index")).ToList();
            if (indexOfCommits.Count <= 0)
            {
                Console.WriteLine(
                    "Did you actually change something in .PMVS directory? Bcs there is no way that you actually created a node with zero commits...so...yeah");
                return;
            }
            
            

            List<string> finish = CreateFinishCommit( indexOfCommits[^1]);
            

            string finishName = Program.ByteArrayToString(
                SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", finish))));
            
            File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", finishName), finish);
            File.WriteAllText(Path.Combine(path, "closed"), finishName);
            File.AppendAllLines(Path.Combine(path,"index"),new string[]{"\n",finishName});
            
            
            JoinAllNodes(nodeName,TerminalApplication);
            

        }

        public static bool IsNodeExists(string nodeName)
        {
            string realNodeName = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeName)));
            foreach (var directory in Directory.GetDirectories(Program.ProjectRoot))
            {
                if (File.ReadLines(Path.Combine(directory,"nodes",realNodeName, "files")).FirstOrDefault() == nodeName)
                {
                    return true;
                }
                
            }
            return false;
        }

        public static void JoinAllNodes(string nodeA,Func<Nodes.ConflictInfo,Task<List<string>>> TerminalApplication =null)
        {
            string nodeName = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeA)));
            
            List<string> AllFiles = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "files")).ToList();
            
            List<string> AllNodes = new();
            
            List<string> AllCommits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "index")).ToList();
            foreach (var node in Directory.GetDirectories(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes")))
            {
                if (!File.Exists(Path.Combine(node, "PARNT"))) continue;
                if (File.ReadAllText(Path.Combine(node, "PARNT")) != nodeName) continue;
                if (!File.Exists(Path.Combine(node, "closed"))) return;
                AllNodes.Add(Path.GetFileName(node));
                
            }
            
            foreach (var node in AllNodes)
            {
                string commitA =File.ReadAllText(Path.Combine(Program.ProjectRoot,".PMVS", "nodes", node, "closed"));
            
                string commitB = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "closed"));
                List<string> finalCommit = Commits.JoinCommits(commitA, commitB,TerminalApplication);
                foreach (var line in finalCommit.Skip(2))
                {
                    if (line.Split(":").Length < 2) continue;
                    string fileName = line.Split(':',2)[1];
                    if(!AllFiles.Contains(fileName))AllFiles.Add(fileName);
                }
                string newcommit = Commits.InitializeCommit(finalCommit, $"Joined {commitA} and {commitB}");
                AllCommits.Add(newcommit);
                File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "files"),AllFiles);
                File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "index"),AllCommits);
                File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "closed"), newcommit);
                
                
                
                
            }
        }
        
        
        
        public static void JoinNodes(string nodeA, string nodeB)
        {
            string pathA = Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", Program.ByteArrayToString(SHA256.Create()
                .ComputeHash(
                    Encoding.UTF8.GetBytes(nodeA))));
            string PathB = Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", Program.ByteArrayToString(SHA256.Create()
                .ComputeHash(
                    Encoding.UTF8.GetBytes(nodeB))));
            
            if (File.Exists(Path.Combine(pathA, "closed")) &&
                File.Exists(Path.Combine(PathB, "closed"))&&
                File.Exists(Path.Combine(pathA,"PARNT"))&&
                    File.Exists(Path.Combine(PathB,"PARNT")))

            {
                
                if (File.ReadLines(Path.Combine(pathA, "PARNT")).First() !=
                    File.ReadLines(Path.Combine(PathB, "PARNT")).First()) return;
              string commitA = Path.GetFileName(File.ReadLines(Path.Combine(pathA,"closed")).First());
              string commitB = Path.GetFileName(File.ReadLines(Path.Combine(PathB,"closed")).First());

              
                Dictionary<string,string> files = new();
                string nameOfParentNode=File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeA))), "PARNT")).First();
                string messateOfParentNode =
                    File.ReadAllLines(Path.Combine(".PMVS", "nodes", nameOfParentNode, "files")).FirstOrDefault();
                foreach (var file in File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits",  commitA)))
                {
                    string[] parsed = file.Split(":");
                    if (parsed.Length < 2) continue;
                    files.Add(parsed[1],parsed[0]);
                    
                    
                }

                foreach (var file in File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits",  commitB)))
                {
                    string[] parsed = file.Split(":",2);
                    if (parsed.Length < 2) continue;
                    if (files.ContainsKey(parsed[1]))
                    {
                      //super
                        var mergedFile = Commits.MergeCommit(parsed[0],files[parsed[1]],info =>Task.FromResult(ResulterInTerminal(info)));
                        List<byte> bytes = new();
                        foreach (var line in mergedFile)
                        {
                            bytes.AddRange(Encoding.UTF8.GetBytes(line));
                        }

                        string fileName=Program.ByteArrayToString(SHA256.Create().ComputeHash(bytes.ToArray()));
                        File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", fileName), mergedFile);
                        files.Remove(parsed[1]);
                        
                        files.Add(parsed[1],fileName);
                        
                    }
                    else
                    {
                        files.Add(parsed[1],parsed[0]);
                    }
                    
                }
                string nameOfNewCommit = Commits.CreateCommit(new [] {"",$"Joining nodes {nodeA}, {nodeB}"});
                List<string> newCommit = new();
                File.WriteAllLines(Path.Combine(".PMVS","nodes",nameOfParentNode,"files"),files.Keys.Prepend(messateOfParentNode));
                Console.WriteLine(nameOfParentNode);
                List<string> Files = new();
                Files.Add(messateOfParentNode);
                foreach (var file in files)
                {
                       newCommit.Add(file.Key+":"+file.Value);
                       Files.Add(file.Key);
                }
                File.WriteAllLines(Path.Combine(".PMVS","commits",nameOfNewCommit),newCommit);
                File.AppendAllLines(Path.Combine(".PMVS","nodes",nameOfParentNode,"index"),new []{nameOfNewCommit});
                File.WriteAllLines(Path.Combine(".PMVS","nodes",nameOfParentNode,"files"),Files);
                
            }
            else
            {
                Console.WriteLine("your nodes aren`t closed or dont have same parent");
            }
        }

        public static void GoOnNodeWithoutRecovery(string node)
        {
            
            if (Directory.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                    Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(node))))))
            {
                string computeHash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(node)));
                List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                    computeHash, "index")).ToList();
                File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"),
                    computeHash);

            }
            else
            {
                try
                {
                    string computeHash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(node)));
                    Directory.CreateDirectory(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                       computeHash));
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "index"),
                        "init");
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "PARNT"),
                        File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")));
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "files"),
                       node);
                    
                    
                    List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                        computeHash, "index")).ToList();
                    File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"),
                        computeHash);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

       
            }
            
        
        }
        public static List<string> CreateFinishCommit(string b)
        {
         
          List<string>lines = File.ReadAllLines(Path.Combine(".PMVS","commits",b)).Skip(2).ToList();

            var finish = new List<string> { b, "Finish node" };
            finish.AddRange(lines); 
            
            
            foreach (var commit in finish)
            {
                Console.WriteLine(commit);
            }
            return finish;
        }

        public static void RecursiveLogHistory(string name,string rootOf, int layer, List<string> allNodes, List<bool> drawLine = null)
        {
            if (drawLine == null)
            {
                drawLine = new();
            }

            if (File.ReadAllText(Path.Combine(".PMVS", "WHERE")) == Path.GetFileName(rootOf))
                Console.ForegroundColor = ConsoleColor.Yellow;
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }

            string final_text = "";
            for (int i = 0; i < layer - 1; i++)
            {
                if (drawLine.Count > i)
                {
                    if (drawLine[i])
                    {
                        final_text += '|' + "   ";
                        continue;
                    }

                }


                final_text += ' ' + "   ";
            }



            if (layer > 0)
            {
                final_text += "|_> " + name;
            }
            else
            {
                final_text += name;
            }

            Console.WriteLine(final_text);



            foreach (var node in allNodes.Where(p =>
                         File.ReadAllText(Path.Combine(".PMVS", "nodes", p, "PARNT")) == rootOf))
            {
                string nameOf = File.ReadLines(Path.Combine(".PMVS", "nodes", node, "files")).First();

                if (node == allNodes.Where(p => File.ReadAllText(Path.Combine(".PMVS", "nodes", p, "PARNT")) == rootOf)
                        .Last())
                {
                    RecursiveLogHistory(nameOf,Path.GetFileName(node), layer + 1, allNodes, new List<bool>(drawLine) { false });
                }
                else
                {
                    RecursiveLogHistory(nameOf,Path.GetFileName(node), layer + 1, allNodes, new List<bool>(drawLine) { true });
                }
            }

        }

        public record ConflictInfo(
            string nodeA,
            string nodeB,
            string original,
            List<string> First,
            List<string> Second,
            List<string> Original,
            List<string> FirstDiff,
            List<string> SecondDiff,
            List<string> Changes
                
            );

        public static ConflictInfo ConflictResulter(string filepath1, string filepath2, string originalFile)
        {
            List<string> First = DiffFiles.BackTraceFile(filepath1);
            List<string> Second = DiffFiles.BackTraceFile(filepath2);
            List<string> allChanges = new();
            List<string> Original = File.ReadAllLines(Path.Combine(Program.ProjectRoot,".PMVS","objects",originalFile)).ToList();
            List<string> FirstDiff = File.ReadAllLines(Path.Combine(Program.ProjectRoot,".PMVS","objects",filepath1)).ToList();
            List<string> SecondDiff = File.ReadAllLines(Path.Combine(Program.ProjectRoot,".PMVS","objects",filepath2)).ToList();
            int firstline = 1;
            int secondline = 1;
            int first = -1;
            int second = -1;
            int line = 0;
            Console.WriteLine(filepath1);
            Console.WriteLine(filepath2);
            while (firstline < FirstDiff.Count || secondline < SecondDiff.Count)
            {
                first = -1;
                second = -1;
                if (firstline < FirstDiff.Count)
                {
                    string[] thisLine = FirstDiff[firstline].Split(':');
                    if (thisLine.Length >= 2)
                    {
                        first = int.Parse(thisLine[0]);
                    }
                    else
                    {
                        firstline++;
                        continue;
                    }
                }

                if (secondline < SecondDiff.Count)
                {
                    string[] thisLine = SecondDiff[secondline].Split(':');
                    if (thisLine.Length >= 2)
                    {
                        second = int.Parse(thisLine[0]);
                        if (first == -1||second< first)
                        {
                            allChanges.Add(SecondDiff[secondline]);
                            secondline++;
                            continue;
                        }
                    }
                    else
                    {
                        secondline++;
                        
                    }
                }

                if (second == -1||first<second)
                {
                    allChanges.Add(FirstDiff[firstline]);
                    firstline++;
                }

                if (second == first)
                {
                    allChanges.Add(FirstDiff[firstline]);
                    allChanges.Add(SecondDiff[secondline]);
                    firstline++;
                    secondline++;
                }
                


            }
            Console.WriteLine("allchanges");
            foreach (var VARIABLE in allChanges)
            {
                Console.WriteLine(VARIABLE);
            }
            Console.WriteLine("konec allchanges");

            return new ConflictInfo(filepath1, filepath2, originalFile,
                First, Second, Original,FirstDiff, SecondDiff, allChanges);
        }

        public static List<string> ResulterInTerminal(ConflictInfo info)
        {
            List<string> ResultedConflict = new();
            Table table = new Table();
            table.AddColumn(Path.GetFileName(info.nodeA));
            table.AddColumn(Path.GetFileName("original"));
            table.AddColumn(Path.GetFileName(info.nodeB));

            int first = 1;
            int second = 1;
            int original = 0;
            int line = 0;
            char ins1;
            char ins2;
            string column1 = "";
            string column2 = "";
            string column3 = "";
            while (first < info.FirstDiff.Count || second < info.SecondDiff.Count || line < info.Original.Count)
            {
                Console.WriteLine($"cycle {line} {first} {second}");
                column1 = "";
                column2 = "";
                column3 = "";
                ins2 = ' ';

                ins1 = ' ';

                if (first < info.FirstDiff.Count)
                {
                    string[] thisLine = info.FirstDiff[first].Split(":", 3);
                    if (thisLine.Length < 2)
                    {
                        first++;
                    }
                    else
                    {
                        if (int.Parse(thisLine[0]) <= line)
                        {
                            ins1 = thisLine[1][0];
                            first++;
                        }
                    }
                  

                }

                if (second< info.SecondDiff.Count)
                {
                    string[] thisLine = info.SecondDiff[second].Split(":", 3);
                    if (thisLine.Length < 2)
                    {
                        second++;
                    }
                    else
                    {
                        if (int.Parse(thisLine[0]) <= line)
                        {
                            ins2 = thisLine[1][0];
                            second++;
                        }
                    }
                   
                }

                if (line < info.First.Count)
                {

                    column1 = info.First[line];
                    
                    if (ins1 == '+')
                    {
                        column1 = "[white on green]" + info.First[line] + "[/]";
                    }
                }

                if (line < info.Original.Count)
                {
                    column2 = info.Original[line];
                    if (ins2 == '-' || ins1 == '-')
                    {
                        column2 = "[white on red]" + info.Original[line] + "[/]";
                    }
                }

                if (line < info.Second.Count)
                {
                    column3 = info.Second[line];
                    if (ins2 == '+')
                    {
                        column3 = "[white on green]" + info.Second[line] + "[/]";
                    }
                  
                }
                Console.WriteLine($"ins1='{ins1}' ins2='{ins2}' first={first}/{info.FirstDiff.Count} second={second}/{info.SecondDiff.Count}");
                line++;
                table.AddRow(column1, column2, column3);
              


            }
            AnsiConsole.Write(table);

            for (int i = 0; i < info.Changes.Count; i++)
            {
                string change =  info.Changes[i];
                string choice = "";
                if (change.Split(":")[1][0] == '+')
                {
                    choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>().Title($"[green]Keep this change?:{change} [/]")
                            .AddChoices("Keep", "Left"));
                }

                if (change.Split(":")[1][0] == '-')
                {
                    choice = AnsiConsole.Prompt(
                        new SelectionPrompt<string>().Title("[red]Keep this change?[/]")
                            .AddChoices("Keep", "Left"));
                }


                if (choice != "Keep")
                {
                    info.Changes.RemoveAt(i);
                    i--;
                }

               
            }
            return info.Changes;
        }



        public static void CreateNode(string[] args)
        {
            if (args.Length < 2)
            {
                return;
            }
            
            if (Directory.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                    Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))))))
            {
                string computeHash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])));
                List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                    computeHash, "index")).ToList();
                versionSystem.Program.ProjectRoot = Directory.GetCurrentDirectory();
                Commits.CommitRecovery(commits[^1]);
                Console.WriteLine(commits[^1]);
                File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"),
                    computeHash);

            }
            else
            {
                try
                {
                    string computeHash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])));
                    Directory.CreateDirectory(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                       computeHash));
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "index"),
                        "init");
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "PARNT"),
                        File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")));
                    File.WriteAllText(
                        Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                           computeHash, "files"),
                        args[1]);
                    
                    
                    List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits",
                        computeHash, "index")).ToList();
                    Commits.CommitRecovery(commits[^1]);
                    File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"),
                        computeHash);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }

       
            }
            
        }
    }