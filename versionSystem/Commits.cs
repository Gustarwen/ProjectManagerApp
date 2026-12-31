using System.Security.Cryptography;
using System.Text;
using Spectre.Console;

namespace versionSystem;

public partial class Commits
{
    //wh
    public static List<string> MergeCommit(string a, string b, Func<Nodes.ConflictInfo,Task<List<string>>> TerminalApplication =null)
    {
       
        int isSameHistory = DiffFiles.IsSameHistory(a, b);
        Console.WriteLine(isSameHistory);
        if (isSameHistory == 1)
        {
            return File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", a)).ToList();
            return new();
        }

        else if (isSameHistory == -1)
        {
            return File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", b)).ToList();
        }
        else
        {
            string file = a;
            while (true)
            {
                if (file[0] == 'o') break;
                file = File.ReadLines(Path.Combine(".PMVS", "objects", file)).First();
            }

            if (TerminalApplication == null) return new();
            try
            {
                TerminalApplication(Nodes.ConflictResulter(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", a),
                    Path.Combine(Program.ProjectRoot, ".PMVS", "objects", b), Path.Combine(file)));
                Console.WriteLine("merguju commity");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
           
            
        }

        return new();
    }
    public static void RecoverCommits(string[] args)
    {
        if (args == null) return;
        if (args.Length < 2) return;
        if (args[1] == "-a")
        {
            if (!Directory.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "commits")))
            {
                return;
            }

            foreach (var file in Directory.GetFiles(Path.Combine(Program.ProjectRoot, ".PMVS", "commits")).ToList())
            {

                string[] Name = File.ReadAllLines(file);
                if (Name.Length < 1) return;

               
            }
        }

        if (args[1] == "-r")
        {


        }

        if (args[1] == "-f")
        {
            if (args.Length < 4) return;
            string[] newArgs = { args[2], args[3], args[4] };
            DiffFiles.RecoveryFile(File.ReadAllLines(args[2]).ToList(), File.ReadAllLines(args[3]).ToList());
        }
    } 
    public void CommitsFindFiles(string[] files, string pathOrigin, string path, List<string> filesPaths)
    {
        if (Path.GetFullPath(path) == Path.GetFullPath(Path.Combine(Program.ProjectRoot, ".PMVS"))) return;
        List<string> index = Directory.GetFiles(Path.Combine(Program.ProjectRoot, ".PMVS", "objects")).ToList();
        foreach (string file in Directory.GetFiles(path))
        {

            string hashOfFile = Program.ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();
            if (File.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", "o" + hashOfFile)))
            {
                filesPaths.Add(hashOfFile + ":" + Path.GetRelativePath(pathOrigin, file)); }

        }

        foreach (string directory in Directory.GetDirectories(path))
        {
            CommitsFindFiles(files, pathOrigin, directory, filesPaths);

        }

        ;


    }
    
    public static List<string> AllCommitsHistory()
    {
        List<string> commits = new();
        string actuallcommit =File.ReadLines( Path.Combine(Program.ProjectRoot,".PMVS","nodes",File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")),"index")).LastOrDefault();
        while (actuallcommit!="init"&&actuallcommit!=null)
        {
            
            commits.Add(actuallcommit);
            actuallcommit = File.ReadLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", actuallcommit))
                .ElementAtOrDefault(0);

        }
        return commits;
    }
    public static void CommitRecovery(string commitName)
    {

        try
        {
            
        
        if (!File.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", commitName)))
        {
            Console.WriteLine(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", commitName)+" "+Directory.GetCurrentDirectory());
            Console.WriteLine("This commit is not exists");
            return;
        }
        string path = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "Path"));
        Console.WriteLine(path);
        //delete all from directory
        foreach (var directory in Directory.GetDirectories(Path.Combine(path)))
        {
            if (directory.Contains(".PMVS")) continue;
            Directory.Delete(directory, true);
        }

        foreach (var file in Directory.GetFiles(path))
        {
            File.Delete(file);
        }

        //whole recovery

        List<string> indexOfObjects = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", commitName)).Skip(2).ToList();
     

        foreach (string file in indexOfObjects)
        {
            string[] DecodeFile = file.Split(':');
            if (DecodeFile.Length < 2)
            {

                continue;
            }

            if (!Directory.Exists(Path.GetDirectoryName(Path.Combine(path, DecodeFile[1]))))
                Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(path, DecodeFile[1])));
            if (DecodeFile[0][0] == 'o')
            {
                File.WriteAllBytes(Path.Combine(path, DecodeFile[1]), File.ReadAllBytes(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", DecodeFile[0])).ToArray());
            }
            else
            {
                File.WriteAllLines(Path.Combine(path, DecodeFile[1]), DiffFiles.BackTraceFile(DecodeFile[0]));


            }


        }
        }
        catch(Exception e)
        {
            Console.WriteLine("Program dont have permission to this folder");
            Console.WriteLine(Directory.GetCurrentDirectory());
            Console.WriteLine(e);
        }
    }

    public static List<string> JoinCommits(string a, string b,Func<Nodes.ConflictInfo,Task<List<string>>> TerminalApplication =null)
    {
        List<string> first = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", a)).ToList();
        List<string> second = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", b)).ToList();
        
        List<string> newCommit = new();
        newCommit.Add("init");
        newCommit.Add("Joined two commits");
        Dictionary<string, string> files1 = new();
        Dictionary<string, string> files2 = new();
        foreach (string file in first.Skip(2))
        {
            if(file.Split(":").Length < 2) continue;
            files1.Add(file.Split(':')[1], file.Split(':')[0]);
        }

        foreach (string file in second.Skip(2))
        {
            if (file.Split(':').Length < 2) continue;
            if (files2.ContainsKey(file.Split(':')[1])) continue;
            files2.Add(file.Split(':')[1], file.Split(':')[0]);
        }

        foreach (string key in files1.Keys)
        {
            if (files2.ContainsKey(key))
            {
                if (files2[key] != files1[key])
                {
                    MergeCommit(files1[key], files2[key],  TerminalApplication);
                    continue;
                }
            }

            newCommit.Add(files1[key] + ":" + key);
            

        }

        foreach (string key in files2.Keys)
        {
            if (!files1.ContainsKey(key))
            {
                newCommit.Add(files2[key]);
            }
        }
        
        return newCommit;



    }
    public static string cleanPathFromDots(string path)
    {
        //comment
        string[] array = path.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string finalPath = string.Empty;
        foreach (string item in array)
        {
            if (item != "..")
            {
                finalPath = Path.Combine(finalPath, item);
            }
        }
        return finalPath;
    }
    public static string CreateCommit(string[] args)
    {
        string message = args[1];

        List<string> list = new();
        //get last commit from actually node
        string prefix = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
            File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")), "index")).ToList().LastOrDefault();
        //adding last commit and message in front of file representing new commit
        list.Add(prefix);
        list.Add(message);


        //adding commit to index
        List<string> index = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "index")).ToList();
        
        //checking if directory is exists
        
        if (!Directory.Exists(Path.Combine(Program.ProjectRoot, ".PMVS", "commits"))) return null;
        
        //gets files for handling from actually node
        
        List<string> FilesToHandle = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",
            File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE")), "files")).ToList();
       
        //gets previous commits files
        Dictionary<string, string> previousCommit =
            File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", prefix)).Skip(2).Select(p => p.Split(':', 2))
                .ToDictionary(p => p[1], p => p[0]);

        foreach (string file in FilesToHandle)
        {
            
            if (!File.Exists(Path.Combine(file))) continue;
            string name = Path.GetFileName(file);
            if (previousCommit.ContainsKey(cleanPathFromDots(file) ))
            {
                
                if (previousCommit[cleanPathFromDots(file)].Substring(1) ==
                    Program.ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower())
                {
                    list.Add(previousCommit[cleanPathFromDots(file)] + ":" + cleanPathFromDots(file));

                }
                else
                {
                    string diffname = Program.ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();

                    string normalName = Directory
                        .EnumerateFiles(Path.Combine(Program.ProjectRoot, ".PMVS", "objects"), "?" + diffname)
                        .FirstOrDefault();
                    if (normalName != null)
                    {
                        list.Add(Path.GetFileName(normalName) + ":" + cleanPathFromDots(file));
                    }
                    else
                    {
                        if (previousCommit[cleanPathFromDots(file)][0] == 'd')
                        {

                            List<string> OldFile = DiffFiles.BackTraceFile(previousCommit[cleanPathFromDots(file)]);
                            List<string> NewFile = File.ReadAllLines(file).ToList();
                            File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", "d" + diffname),
                                DiffFiles.CreateDiffFile(previousCommit[cleanPathFromDots(file)], OldFile, NewFile));
                            list.Add("d" + diffname + ":" + cleanPathFromDots(file));
                        }
                        else
                        {
                            List<string> OldFile = DiffFiles.BackTraceFile(previousCommit[cleanPathFromDots(file)]);
                            List<string> NewFile = File.ReadAllLines(file).ToList();
                            File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", "d" + diffname),
                                DiffFiles.CreateDiffFile(previousCommit[cleanPathFromDots(file)], OldFile, NewFile));
                            list.Add("d" + diffname + ":" + cleanPathFromDots(file));

                        }
                    }
                }
            }
            else
            {
                if (!File.Exists(file)) continue;
                string diffname = Program.ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();

                string originalFile = Directory
                    .EnumerateFiles(Path.Combine(Program.ProjectRoot, ".PMVS", "objects"), "?" + diffname).FirstOrDefault();
                if (originalFile != null)
                {
                    list.Add(Path.GetFileName(originalFile) + ":" + cleanPathFromDots(file));
                }
                else
                {
                    List<string> newObject = new();
                    newObject.Add(file);
                    newObject.AddRange(File.ReadAllLines(file));
                    File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", "o" + diffname), newObject);
                    list.Add("o" + diffname + ":" +cleanPathFromDots(file));
                }
            }


        }

        message += DateTime.Now;
        string commit = "";
        string commitName = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(message))).ToLower();
        if (commitName == prefix) return null;
        File.WriteAllLines(
            Path.Combine(Program.ProjectRoot, ".PMVS", "commits",
                Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(message))).ToLower()), list);
        string actuallNode = File.ReadAllText(Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE"));
        List<string> content = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", actuallNode, "index"))
            .ToList();
        content.Add(Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(message))).ToLower());
        File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", actuallNode, "index"), content);
        return commitName;


    }

    public static string InitializeCommit(List<string> theCommit,string commitMessage)
    {
        commitMessage += DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        string commithash = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(commitMessage)));
        File.WriteAllLines(Path.Combine(Program.ProjectRoot,".PMVS", "commits", commithash),theCommit);
        return commithash;
    }
    
    public static void RollBack()
    {
        List<string> commits = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",File.ReadAllText(Path.Combine(".PMVS","WHERE")),"index")).ToList();
        
        string commitHash = commits.LastOrDefault();
        if (commitHash == null || commits.Count<2) return;
        File.Delete(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", commitHash));
        commits.Remove(commitHash);
        File.WriteAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes",File.ReadAllText(Path.Combine(".PMVS","WHERE")),"index"), commits);
        
        
    }

    public static void LastCommitRecapitulation(string node)
    {
        string RealNodeName = Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(node)));
        string where = Path.Combine(Program.ProjectRoot, ".PMVS", "WHERE");
        string prevCommit = File.ReadLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", RealNodeName, "index")).ElementAtOrDefault(^2);
        if (prevCommit == null) return;
        HashSet<string> CompareThis = File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", prevCommit)).Skip(2).ToHashSet();
    
        string commit = File.ReadLines(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes", RealNodeName, "index")).LastOrDefault();
        if (commit == null || prevCommit == null) return;
        HashSet<string> WithTHis =    File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "commits", commit)).Skip(2).ToHashSet();
        int add = 0;
        int removed = 0;
        //removed was file, that is in prev commit but not in commit
        //added was file, that is in commit, but is not exists in prev commit
        add = WithTHis.Except(CompareThis).Count();
        removed = CompareThis.Except(WithTHis).Count();
       var table = new Table();
       table.AddColumn("Removed");
       table.AddColumn("Added");
      table.AddRow("[red]"+removed.ToString()+"[/]","[green]"+add.ToString()+"[/]");
       AnsiConsole.Write(table);
    }
    public static void LogHistory()
    {
        List<string> commitsList = Directory.GetDirectories(Path.Combine(Program.ProjectRoot, ".PMVS", "nodes")).ToList();
        string rootList = "";
        foreach (string dir in commitsList)
        {
            if (!File.Exists(Path.Combine(dir, "PARNT"))) rootList = Path.GetFileName(dir);
        }

        commitsList.Remove(rootList);
        Nodes.RecursiveLogHistory("init",rootList, 0, commitsList.Where(p => File.Exists(Path.Combine(p, "PARNT"))).ToList());
        Console.ForegroundColor = ConsoleColor.White;
    }
}