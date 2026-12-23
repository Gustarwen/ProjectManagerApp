using System.Security.Cryptography;
using System.Text;
using Spectre.Console;

namespace versionSystem;

public class Nodes
{
    public static void AddFiles(List<string> path)
    {

       
        Program.CopyDirectory(File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")), path[1],
            Path.Combine(Program.ProjectRoot, ".PMVS", "objects"));
    }

    public static void CloseNode(string nodeName)
    {
        string path = (Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
            Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeName)))));
        if (!Directory.Exists(path))
        {
            Console.WriteLine("Could not find node " + nodeName);
            return;
        }
      
        foreach (var node in Directory.GetDirectories(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes")))
        {
            string parent = "";
            if (File.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", node, "PARNT")))
            {
                parent = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", node, "PARNT"));
                Console.WriteLine(parent + " "+Path.GetFileName(path));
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
        if (indexOfCommits.Count < 0)
        {
            Console.WriteLine(
                "Did you actually change something in .PMVS directory? Bcs there is no way that you actually created a node with zero commits...so...yeah");
            return;
        }

      

        Dictionary<string, string> firstCommit = File
            .ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", indexOfCommits[0])).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);
        Dictionary<string, string> secondCommit = File
            .ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", indexOfCommits[^1])).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);

        File.WriteAllLines(
            Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeName))), "closed"),
            CreateFinishCommit(indexOfCommits[0], indexOfCommits[^1]));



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
        Console.WriteLine("This node is not exists");
        return false;
    }

    public static void JoinAllNodes(string nodeA)
    {
        string nodeName = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeA)));
        List<string> AllFiles = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "files")).ToList();
        List<string> AllNodes = new();
        foreach (var file in Directory.GetDirectories(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes")))
        {
            if (!File.Exists(Path.Combine(file, "PARNT"))) continue;
            if (File.ReadAllText(Path.Combine(file, "PARNT")) != nodeName) continue;
            if (File.ReadAllText(Path.Combine(file, "closed")) != nodeName) return;

            AllNodes.Add(Path.GetFileName(file));
            Console.WriteLine(file);
            
        }

        foreach (var node in AllNodes)
        {
            string commitA =File.ReadAllText(Path.Combine(Program.ProjectRoot,".PMVS", "nodes", node, "closed"));
            string commitB = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", nodeName, "closed"));
            List<string> finalCommit = Commits.JoinCommits(commitA, commitB);
            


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
          Console.WriteLine(commitA);

          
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
                  
                    var mergedFile = Commits.MergeCommit(parsed[0],files[parsed[1]]);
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
            Console.WriteLine(files.Count);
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
            File.WriteAllText(Path.Combine(".PMVS","nodes",nameOfParentNode,"index"),nameOfNewCommit);
            File.WriteAllLines(Path.Combine(".PMVS","nodes",nameOfParentNode,"files"),Files);
            
        }
        else
        {
            Console.WriteLine( Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(nodeB))));
            Console.WriteLine("your nodes aren`t closed or dont have smae parent");
        }
    }

    public static List<string> CreateFinishCommit(string a, string b)
    {
        Dictionary<string, string> firstCommit = File
            .ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", a)).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);
        Dictionary<string, string> secondCommit = File
            .ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", b)).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);
        List<string> finishCommit = new();
        finishCommit.Add(b);
        finishCommit.Add("");
        foreach (var key in secondCommit.Keys)
        {
            if (firstCommit.ContainsKey(key))
            {
                if (firstCommit[key] == secondCommit[key])
                {

                    finishCommit.Add(firstCommit[key] + ":" + key);
                    continue;

                }

                string name = "d" + Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(a + b)));
                File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", name),
                    DiffFiles.CreateDiffFile(secondCommit[key],
                        File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", firstCommit[key])).ToList(),
                        File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", secondCommit[key])).ToList()));
                finishCommit.Add(name + ":" + key);

            }
        }

        return finishCommit;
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

    public static List<string> ConflictResulter(string filepath1, string filepath2, string originalFile)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var table = new Table()
            .AddColumn(Path.GetFileName(filepath1))
            .AddColumn("Original")
            .AddColumn(Path.GetFileName(filepath2));
        List<string> newFile = new();
       
        List<string> First = DiffFiles.BackTraceFile(filepath1);
        List<string> Second = DiffFiles.BackTraceFile(filepath2);
        List<string> Original = File.ReadAllLines(originalFile).ToList();
        List<string> FirstDiff = DiffFiles.CreateDiffFile(Path.GetFileName(filepath1), Original, DiffFiles.BackTraceFile(filepath1)).ToList();
        List<string> SecondDiff = DiffFiles.CreateDiffFile(Path.GetFileName(filepath2), Original, DiffFiles.BackTraceFile(filepath2)).ToList();
       

        //prosim te... vrat se potom sem...tady to dodelej.
        //kazdy radek se zmenou bude obsahovat barvu...aby uzivatel vedel co se tam pridava
        //to je asi realne vse
      
       
        int diffFile1 = 0;
        int diffFile2 = 0;
        string[] line;
        
        int firstDiffNextLine = 0;
        int secondDiffNextLine = 0;
        char action1 = ' ';
        char action2 = ' ';
        for (int i = 0; i < Math.Max(File.ReadAllLines(originalFile).Length,Math.Max(First.Count,Second.Count)); i++)
        {
            if(diffFile1 <FirstDiff.Count)
            {
                line = FirstDiff[diffFile1].Split(":");
                if (line.Length >= 3)
                {
                       
                    firstDiffNextLine = int.Parse(line[0]);
                    if (firstDiffNextLine <= i)
                    {
                        newFile.Add(FirstDiff[diffFile1]);
                        action1 = line[1][0];
                        diffFile1++;
                    }
                }
              
                
            }
                
            if(diffFile2 <SecondDiff.Count)
            {
                line = SecondDiff[diffFile2].Split(":");
                if (line.Length >= 3)
                {
                    secondDiffNextLine = int.Parse(line[0]);
                    if (secondDiffNextLine <= i)
                    {
                        newFile.Add(SecondDiff[diffFile2]);
                        action2 = line[1][0];
                        diffFile2++;
                    }
                }
              
                
            }
            string[] row = new string[3]{"","",""};
            if(First.Count>i)row[0] =    Markup.Escape(First[i]);
            if(Original.Count>i)row[1] = Markup.Escape(Original[i]);
            if(Second.Count>i)row[2] =   Markup.Escape(Second[i]);
            if (action1 == '-' || action2 == '-')
            {
                row[1] = "[white on red]"+row[1] + "[/]";
            }
            if(action1 == '+'){row[0]="[white on green]"+row[0] + "[/]";}
            if(action2 == '+'){row[2]="[white on green]"+row[2] + "[/]";}

                
            table.AddRow(row);
            action1 = ' ';
            action2 = ' ';

                
        }
        
            
        AnsiConsole.Write(table);
        Console.WriteLine(newFile.Count);
        for (int i = 0; i < newFile.Count; i++)
        {
            string choice = "";
            if (newFile[i].Split(":")[1][0] == '-')
            {
                choice =AnsiConsole.Prompt(new SelectionPrompt<string>().Title("[red]"+Markup.Escape(newFile[i])+"[/]")
                    .AddChoices(new string[] { "Keep", "Left" }));
            }
            else
            {
                choice = AnsiConsole.Prompt(new SelectionPrompt<string>()
                    .Title("[green]" + Markup.Escape(newFile[i]) + "[/]")
                    .AddChoices(new string[] { "Keep", "Left" }));
            }
            if(choice == "Left"){newFile.RemoveAt(i);}


        }
        
        
        return newFile; 
    }
    //create a node

    public static void CreateNode(string[] args)
    {
        if (args.Length < 2)
        {
            return;
        }

        Console.WriteLine(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
            Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])))));
        if (Directory.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))))))
        {
            string computeHash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])));
            List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                computeHash, "index")).ToList();
            Commits.CommitRecovery(commits[^1]);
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
                
                
                List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
                    computeHash, "index")).ToList();
                File.WriteAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"),
                    computeHash);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine("Node created");
        }
        
    }
}