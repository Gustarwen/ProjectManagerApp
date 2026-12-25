using System.Reflection.Metadata.Ecma335;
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
        
        

        List<string> finish = CreateFinishCommit( indexOfCommits[0],indexOfCommits[^1]);
        

        string finishName = Program.ByteArrayToString(
            SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(string.Join("\n", finish))));
        
        File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", finishName), finish);
        File.WriteAllText(Path.Combine(path, "closed"), finishName);
        File.AppendAllLines(Path.Combine(path,"index"),new string[]{"\n",finishName});
        
        
        JoinAllNodes(nodeName);
        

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

    public static void JoinAllNodes(string nodeA)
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
            List<string> finalCommit = Commits.JoinCommits(commitA, commitB);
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

    public static List<string> CreateFinishCommit(string a, string b)
    {
        var lines = File.ReadAllLines(
            Path.Combine(Program.ProjectRoot, ".PMVS", "commits", b)).Skip(2);

        var finish = new List<string> { a, "Finish node" };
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
      
       
        int diffFile1 = 1;
        int diffFile2 = 1;
        string[] line;
        
        int firstDiffNextLine = 0;
        int secondDiffNextLine = 0;
        char action1 = ' ';
        char action2 = ' ';
        for (int i = 0; i < Math.Max(File.ReadAllLines(originalFile).Length,Math.Max(First.Count,Second.Count)); i++)
        {

            if(diffFile1 <FirstDiff.Count)
            {
                line = FirstDiff[diffFile1].Split(":",3);
                if (line.Length >= 3)
                {
                       
                    firstDiffNextLine = int.Parse(line[0]);
                    Console.WriteLine("this is conflict resutler");
                        newFile.Add(FirstDiff[diffFile1]);
                        
                        action1 = line[1][0];
                        diffFile1++;
                    
                }
              
                
            }
                
            if(diffFile2 <SecondDiff.Count)
            {
                line = SecondDiff[diffFile2].Split(":",3);
                if (line.Length >= 3)
                {
                    secondDiffNextLine = int.Parse(line[0]);
                   
                    
                        newFile.Add(SecondDiff[diffFile2]);
                        action2 = line[1][0];
                        diffFile2++;
                    
                }
              
                
            }
            string[] row = new string[3]{"","",""};
            table.AddRow(row);
            action1 = ' ';
            action2 = ' ';

                
        }

        return  new(filepath1, filepath2, originalFile, First, Second, Original,FirstDiff,SecondDiff,newFile);




    }

    public static void ResulterInTerminal(ConflictInfo info)
    {
        Table table = new Table();
        table.AddColumn(Path.GetFileName(info.nodeA));
        table.AddColumn(Path.GetFileName(info.original));
        table.AddColumn(Path.GetFileName(info.nodeB));

        int first = 0;
        int second = 0;
        int original = 0;
        int line = 0;
        while (first < info.FirstDiff.Count || second < info.SecondDiff.Count || original < info.Original.Count)
        {
                int firstLine = 0;
                while (firstLine <= line)
                {
                    if (info.First.Count > first)
                    {
                        string[] thisLine = info.First[first].Split(":", 3);
                        firstLine = int.Parse(thisLine[0]);
                        if (firstLine <= line)
                        {
                            char action = thisLine[1][0];
                            switch (action)
                            {
                                case '+':

                                    break;
                                case '-': break;

                            }
                        }






                    }
                }

        }
    
        return;
    }
    //TIP: it will take files, that have to be commited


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