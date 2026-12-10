using System.Security.Cryptography;
using System.Text;
using Spectre.Console;

namespace versionSystem;
//oprav recovery je ti to jasne?
class Program
{
    private static List<string> thisLCS(string[] a, string[] b)
    {
        //matrix 
        /*
         *
         *  [x][y]
         */
        if (a.Length == 0 || b.Length == 0) return new();
        int[,] matrix = new int[a.Length + 1, b.Length + 1];
        List<string> final = new();
        for (int x = 0; x < a.Length + 1; x++)
        {
            for (int y = 0; y < b.Length + 1; y++)
            {
                matrix[x, y] = 0;
            }
        }

        //initialize the matrix
        for (int y = 1; y < b.Length + 1; y++)
        {

            for (int x = 1; x < a.Length + 1; x++)
            {
                {
                    matrix[x, y] = Math.Max(matrix[x - 1, y], matrix[x, y - 1]);
                    if (a[x - 1] == b[y - 1])
                    {
                        matrix[x, y] = matrix[x - 1, y - 1] + 1;

                    }





                }

            }





            //the algorythm




        }

        int x2 = a.Length;
        int y2 = b.Length;

        while (x2 != 0 && y2 != 0)
        {
            if (a[x2 - 1] == b[y2 - 1])
            {
                final.Add(a[x2 - 1]);
                x2--;
                y2--;

            }
            else
            {
                if (matrix[x2 - 1, y2] > matrix[x2, y2 - 1])
                {
                    x2--;
                    continue;
                }

                y2--;

            }


        }

        List<string> final2 = new();
        for (int i = final.Count - 1; i > -1; i--)
        {
            final2.Add(final[i]);
        }



        return final2;
    }


/*
 * commits contains
 * commits
 *
 * commits contains
 * object link and path
 */
//create a node
    private static void CreateNode(string[] args)
    {
        if (args.Length < 2)
        {
            return;
        }

        Console.WriteLine(Path.Combine(ProjectRoot, ".PMVS", "nodes",
            ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])))));
        if (Directory.Exists(Path.Combine(ProjectRoot, ".PMVS", "nodes",
                ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))))))
        {
            string computeHash = ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])));
            List<string> commits = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes",
                computeHash, "index")).ToList();
            CommitRecovery(commits[^1]);
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE"),
                computeHash);

        }
        else
        {
            try
            {

                Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "nodes",
                    ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1])))));
                File.WriteAllText(
                    Path.Combine(ProjectRoot, ".PMVS", "nodes",
                        ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))), "index"),
                    "init");
                File.WriteAllText(
                    Path.Combine(ProjectRoot, ".PMVS", "nodes",
                        ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))), "PARNT"),
                    File.ReadAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE")));
                File.WriteAllText(
                    Path.Combine(ProjectRoot, ".PMVS", "nodes",
                        ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(args[1]))), "files"),
                    "");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            Console.WriteLine("Node created");
        }
    }

//checks, what diffs was made in two commits


    private static string ProjectRoot = Directory.GetCurrentDirectory();

    //--init create a directory for saving versions and files
    private static void InitializeProject()
    {



        Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS"));
        Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "objects"));
        Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "commits"));

        Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "nodes"));
        Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init"));
        File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init", "index"), "init");
        File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init", "files"), "");
        File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "index"), "");
        File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "commits", "init"), "");
        File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE"), "init");
        Console.WriteLine(Path.GetFullPath(ProjectRoot));


    }

    //using by --add for recursively copying files
    private static void CopyDirectory(string node, string source, string target)
    {
        foreach (string file in Directory.GetFiles(source))
        {
            Console.WriteLine(file);
            try
            {
                string[] fileName =
                {
                    BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).Replace("-", "")
                        .ToLowerInvariant()
                };
                if (!File.Exists(Path.Combine(target, "o" + fileName[0])))
                {
                    List<string> newObject = new();
                    newObject.Add(Path.Combine(target, file));
                    newObject.AddRange(File.ReadAllLines(file));
                    File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", "o" + fileName[0]), newObject);

                }

                List<string> contentOfFiles =
                    File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", node, "files")).ToList();
                if (!contentOfFiles.Contains(file)) contentOfFiles.Add(file);
                File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", node, "files"), contentOfFiles);
                Console.WriteLine("File " + file + " was added.");


            }
            catch (Exception e)
            {
                Console.WriteLine($"file {file} can't be added bcs:{e.Message}");
            }
        }

        foreach (string dir in Directory.GetDirectories(source))
        {

            if (Path.GetFileName(dir) == ".PMVS") continue;
            CopyDirectory(node, dir, Path.Combine(target, Path.GetFileName(dir)));
            Console.WriteLine($"added {Path.GetFileName(dir)}");
        }
    }

    //--add for add files to objects if there is nothing like this
    private static void AddFiles(List<string> path)
    {
        if (path.Count < 2) return;
        if (path == null || path[1].Length == 0) return;
        CopyDirectory(File.ReadAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE")), path[1],
            Path.Combine(ProjectRoot, ".PMVS", "objects"));
    }

    //converts bytes to string
    static string ByteArrayToString(byte[] arrInput)
    {
        int i;
        StringBuilder sOutput = new StringBuilder(arrInput.Length);
        for (i = 0; i < arrInput.Length; i++)
        {
            sOutput.Append(arrInput[i].ToString("X2"));
        }

        return sOutput.ToString();
    }

    //--help
    private static void ShowHelp()
    {
        Console.WriteLine("""
                          This is Project Manager Version System
                          Version 0.0.1
                          Using:
                            ./versionSystem <subCommand> [arguments]
                            
                            SubCommands:
                                --init                                                   Initialize space for Project Manager Version System - i recommend to call it as first command.
                                --node <name>                                            If node is not exist, create node with this name, else it will show you existing node with this name.
                                --add <path>                                             Add files for version them. Just call it, when your project is in more directories.
                                --commit <"message">                                     Create commit with message you specify. Warning> message is then a name of commit.
                                --NodesLog                                                Show you all nodes and relationships between each node.
                                --diff <old file> <new file> <path>                     When you want to recovery file using diff file
                                --remove                                                 Remove before initialized files.
                          Examples:
                            versionSystem --init
                            versionSystem --NodesLog
                            versionSystem --remove
                            versionSystem --add .
                            versionSystem --commit "first commit"
                            versionSystem --recovery -r "first commit" .
                          """);
    }

    //just for subcommands
    private static void CommandDictionary(string[] cmd)
    {
        string[] args = cmd;
        switch (args[0])
        {
            case "--help": ShowHelp(); break;
            case "--diff":
                File.WriteAllLines(Path.Combine(args[3]),CreateDiffFile(args[3], File.ReadAllLines(args[1]).ToList(),
                    File.ReadAllLines(args[2]).ToList())); break;
            case "--join": JoinCommits(args[1], args[2]); break;
            case "--version": break;
            case "--init": InitializeProject(); break;
            case "--NodesLog": LogHistory(); break;
            case "--add": AddFiles(args.ToList()); break;

            case "--commit":
                CreateCommit(args.ToArray());
                break;
            case "--closeNode": CloseNode(args[1]); break;
            case "--merge": MergeCommit(args[1], args[2]); break;
            case "--remove": Remove(); break;
            case "--recovery": RecoverCommits(args.ToArray()); break;
            case "--node": CreateNode(args); break;


            default: Console.WriteLine("Unknown command " + args[0]); break;
        }
    }

    //remove what --init created
    private static void Remove()
    {
        if (!Directory.Exists(Path.Combine(ProjectRoot, ".PMVS"))) return;
        Directory.Delete(Path.Combine(ProjectRoot, ".PMVS"), true);
    }

    //recovery of commit
    private static void RecoverCommits(string[] args)
    {
        if (args == null) return;
        if (args.Length < 2) return;
        if (args[1] == "-a")
        {
            if (!Directory.Exists(Path.Combine(ProjectRoot, ".PMVS", "commits")))
            {
                return;
            }

            foreach (var file in Directory.GetFiles(Path.Combine(ProjectRoot, ".PMVS", "commits")).ToList())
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
            RecoveryFile(File.ReadAllLines(args[2]).ToList(), File.ReadAllLines(args[3]).ToList());
        }
    }

    //create commit with files
    private static void CommitsFindFiles(string[] files, string pathOrigin, string path, List<string> filesPaths)
    {
        if (Path.GetFullPath(path) == Path.GetFullPath(Path.Combine(ProjectRoot, ".PMVS"))) return;
        List<string> index = Directory.GetFiles(Path.Combine(ProjectRoot, ".PMVS", "objects")).ToList();
        foreach (string file in Directory.GetFiles(path))
        {

            string hashOfFile = ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();
            if (File.Exists(Path.Combine(ProjectRoot, ".PMVS", "objects", "o" + hashOfFile)))
            {
                filesPaths.Add(hashOfFile + ":" + Path.GetRelativePath(pathOrigin, file));
                Console.WriteLine(hashOfFile);
            }

        }

        foreach (string directory in Directory.GetDirectories(path))
        {
            CommitsFindFiles(files, pathOrigin, directory, filesPaths);

        }

        ;


    }

    private static void CloseNode(string nodeName)
    {
        if (!Directory.Exists(Path.Combine(ProjectRoot, ".PMVS", "nodes",
                ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(nodeName))))))
        {
            Console.WriteLine("Could not find node " + nodeName);

        }

        List<string> indexOfCommits = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", nodeName)).ToList();
        if (indexOfCommits.Count < 0)
        {
            Console.WriteLine(
                "Did you actually change something in .PMVS directory? Bcs there is no way that you actually created a node with zero commits...so...yeah");
            return;
        }

        if (indexOfCommits.Count < 2)
        {



        }

        Dictionary<string, string> firstCommit = File
            .ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", indexOfCommits[0])).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);
        Dictionary<string, string> secondCommit = File
            .ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", indexOfCommits[^1])).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);

        File.WriteAllLines(
            Path.Combine(ProjectRoot, ".PMVS", "nodes",
                ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(nodeName))), "closed"),
            CreateFinishCommit(indexOfCommits[0], indexOfCommits[^1]));



    }

    private static void CommitRecovery(string commitName)
    {


        if (!File.Exists(Path.Combine(ProjectRoot, ".PMVS", "commits", commitName)))
        {
            Console.WriteLine("This commit is not exists");
        }

        //delete all from directory
        foreach (var directory in Directory.GetDirectories(Path.Combine(ProjectRoot)))
        {
            if (directory.Contains(".PMVS")) continue;
            Directory.Delete(directory, true);
        }

        foreach (var file in Directory.GetFiles(ProjectRoot))
        {
            File.Delete(file);
        }

        //whole recovery

        List<string> indexOfObjects =
            File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", commitName)).ToList();

        foreach (string file in indexOfObjects)
        {
            string[] DecodeFile = file.Split(':');
            if (DecodeFile.Length < 2)
            {

                continue;
            }

            if (!Directory.Exists(Path.GetDirectoryName(Path.Combine(ProjectRoot, DecodeFile[1]))))
                Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(ProjectRoot, DecodeFile[1])));
            if (DecodeFile[0][0] == 'o')
            {
                File.WriteAllLines(Path.Combine(ProjectRoot, DecodeFile[1]),
                    File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", DecodeFile[0])).Skip(1));
            }
            else
            {
                File.WriteAllLines(Path.Combine(ProjectRoot, DecodeFile[1]), BackTraceFile(DecodeFile[0]));


            }


        }
    }

    private static List<string> ConflictResulter(string filepath1, string filepath2, string originalFile)
    {
        Console.OutputEncoding = Encoding.UTF8;
        var table = new Table()
            .AddColumn(Path.GetFileName(filepath1))
            .AddColumn("Original")
            .AddColumn(Path.GetFileName(filepath2));
        List<string> newFile = new();
       
        List<string> First = BackTraceFile(filepath1);
        List<string> Second = BackTraceFile(filepath2);
        List<string> Original = File.ReadAllLines(originalFile).Skip(1).ToList();
        List<string> FirstDiff = CreateDiffFile(Path.GetFileName(filepath1), Original, BackTraceFile(filepath1)).Skip(1).ToList();
        List<string> SecondDiff =CreateDiffFile(Path.GetFileName(filepath2), Original, BackTraceFile(filepath2)).Skip(1).ToList();
       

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

    private static int IsSameHistory(string filename1, string filename2)
    {
        /*
         * 1 = filename1 je v hiearchii vys nez filename2
         * 0 = zadna korelace
         * -1 filename2 > filename1
         */
        HashSet<string> filePath = new();
        string file = filename1;
        while (true)
        {

            //co to ma znamenat
            if (file[0] == 'o')
            {
                file = filename2;
                break;
            }
            file = File.ReadLines(Path.Combine(".PMVS", "objects", file)).FirstOrDefault();
            if (file == null) break;
            if (file == filename2)
            {
                return 1;
            }

            filePath.Add(file);
            if (file[0] == 'o')
            {
                file = filename2;
                break;
            }
        }

        while (true)
        {
            if (file[0] == 'o') break;
            file = File.ReadLines(Path.Combine(".PMVS", "objects", file)).First();
            if (file == null) break;
            if (filePath.Contains(file))
            {
                if (file[0] == 'o') continue;
                return -1;
            }


        }

        return 0;


    }

    //join two commits and creates one
    //jako a a b se bere nazev commitud
    private static void JoinCommits(string a, string b)
    {
        List<string> first = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", a)).ToList();
        List<string> second = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", b)).ToList();
        List<string> newCommit = new();
        Dictionary<string, string> files1 = new();
        Dictionary<string, string> files2 = new();
        foreach (string file in first.Skip(2))
        {

            files1.Add(file.Split(':')[1], file.Split(':')[0]);
        }

        foreach (string file in second.Skip(2))
        {
            files2.Add(file.Split(':')[1], file.Split(':')[0]);
        }

        foreach (string key in files1.Keys)
        {
            if (files2.ContainsKey(key))
            {
                if (files2[key] != files1[key])
                {
                    if ((files1[key][0] == 'o' && files2[key][0] == 'd'))
                    {
                        newCommit.Add(files2[key]);
                        continue;
                    }
                    else if ((files1[key][0] == 'd' && files2[key][0] == 'o'))
                    {
                        newCommit.Add(files1[key]);
                        continue;
                    }

                    MergeCommit(files1[key], files2[key]);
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



    }

    private static List<string> CreateFinishCommit(string a, string b)
    {
        Dictionary<string, string> firstCommit = File
            .ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", a)).Skip(2)
            .Select(line => line.Split(':', 2)).ToDictionary(p => p[1], p => p[0]);
        Dictionary<string, string> secondCommit = File
            .ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", b)).Skip(2)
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

                string name = "d" + ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(a + b)));
                File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", name),
                    CreateDiffFile(secondCommit[key],
                        File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", firstCommit[key])).ToList(),
                        File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", secondCommit[key])).ToList()));
                finishCommit.Add(name + ":" + key);

            }
        }

        return finishCommit;
    }

    private static void IncreaseByteArrayByOne(byte[] array)
    {
        bool add = true;
        for (int i = array.Length - 1; i > 0; i++)
        {
            array[i]++;
            if (array[i] == 0) break;
        }
    }

//creates a commit
    private static void CreateCommit(string[] args)

    {
        string message = args[1];

        List<string> list = new();
        string prefix = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes",
            File.ReadAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE")), "index")).ToList()[^1];
        list.Add(prefix);


        list.Add(message);



        List<string> index = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "index")).ToList();

        if (!Directory.Exists(Path.Combine(ProjectRoot, ".PMVS", "commits"))) return;
        List<string> FilesToHandle = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes",
            File.ReadAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE")), "files")).ToList();
        Dictionary<string, string> previousCommit =
            File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "commits", prefix)).Select(p => p.Split(':', 2))
                .Skip(2).ToDictionary(p => p[1], p => p[0]);

        foreach (string file in FilesToHandle)
        {
            Console.WriteLine(file);
            string name = Path.GetFileName(file);
            if (previousCommit.ContainsKey(file))
            {
                if (previousCommit[file].Substring(1) ==
                    ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower())
                {
                    list.Add(previousCommit[file] + ":" + file);

                }
                else
                {
                    string diffname = ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();

                    string normalName = Directory
                        .EnumerateFiles(Path.Combine(ProjectRoot, ".PMVS", "objects"), "?" + diffname)
                        .FirstOrDefault();
                    if (normalName != null)
                    {
                        list.Add("o" + normalName + ":" + file);
                            }
                    else
                    {
                        if (previousCommit[file][0] == 'd')
                        {

                            List<string> OldFile = BackTraceFile(previousCommit[file]);
                            List<string> NewFile = File.ReadAllLines(file).ToList();
                            File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", "d" + diffname),
                                CreateDiffFile(previousCommit[file], OldFile, NewFile));
                            list.Add("d" + diffname + ":" + file);
                               }
                        else
                        {
                            List<string> OldFile = BackTraceFile(previousCommit[file]);
                            List<string> NewFile = File.ReadAllLines(file).ToList();
                            File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", "d" + diffname),
                                CreateDiffFile(previousCommit[file], OldFile, NewFile));
                            list.Add("d" + diffname + ":" + file);

                        }
                    }
                }
            }
            else
            {
                if (!File.Exists(file)) continue;
                string diffname = ByteArrayToString(SHA256.Create().ComputeHash(File.ReadAllBytes(file))).ToLower();

                 string originalFile = Directory
                    .EnumerateFiles(Path.Combine(ProjectRoot, ".PMVS", "objects"), "?" + diffname).FirstOrDefault();
                if (originalFile != null)
                {
                    list.Add(Path.GetFileName(originalFile) + ":" + file);
                }
                else
                {
                    List<string> newObject = new();
                    newObject.Add(file);
                    newObject.AddRange(File.ReadAllLines(file));
                    File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", "o" + diffname), newObject);
                    list.Add("o" + diffname + ":" + file);
                   }
            }


        }

        message += DateTime.Now;
        string commit = "";

        File.WriteAllLines(
            Path.Combine(ProjectRoot, ".PMVS", "commits",
                ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(message)))).ToLower(), list);
        string actuallNode = File.ReadAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE"));
        List<string> content = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", actuallNode, "index"))
            .ToList();
        content.Add(ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(message))).ToLower());
        File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", actuallNode, "index"), content);

   

    }

//recurisvely found and create latest version from diff files
    private static List<string> BackTraceFile(string deltaFileName)
    {
        deltaFileName = Path.GetFileName(deltaFileName);

        if (deltaFileName[0] == 'o')
        {
            return File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", deltaFileName)).Skip(1).ToList();
        }

        List<string> deltaFile =
            File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", deltaFileName)).ToList();
        List<string> nextFile = BackTraceFile(deltaFile[0]);

        return RecoveryFile(nextFile, deltaFile);


    }

    private static void LogHistory()
    {
        List<string> commitsList = Directory.GetDirectories(Path.Combine(ProjectRoot, ".PMVS", "nodes")).ToList();
        string rootList = "";
        foreach (string dir in commitsList)
        {
            if (!File.Exists(Path.Combine(dir, "PARNT"))) rootList = Path.GetFileName(dir);
        }

        commitsList.Remove(rootList);
        RecursiveLogHistory(rootList, 0, commitsList.Where(p => File.Exists(Path.Combine(p, "PARNT"))).ToList());
        Console.ForegroundColor = ConsoleColor.White;
    }

    //merge commit (prvni file, druhy file)
    private static List<string> MergeCommit(string a, string b)
    {
        int isSameHistory = IsSameHistory(a, b);
        Console.WriteLine(isSameHistory);
        if (isSameHistory == 1)
        {
            return File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", a)).ToList();
        }

        else if (isSameHistory == -1)
        {
            return File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "objects", b)).ToList();
        }
        else
        {
            string file = a;
            while (true)
            {
                if (file[0] == 'o') break;
                file = File.ReadLines(Path.Combine(".PMVS", "objects", file)).First();
            }

            ConflictResulter(Path.Combine(ProjectRoot, ".PMVS", "objects", a),
                Path.Combine(ProjectRoot, ".PMVS", "objects", b), Path.Combine(".PMVS","objects",file));
        }

        return new();
    }

    private static void RecursiveLogHistory(string rootOf, int layer, List<string> allNodes, List<bool> drawLine = null)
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
            final_text += "|_> " + rootOf;
        }
        else
        {
            final_text += rootOf;
        }

        Console.WriteLine(final_text);



        foreach (var node in allNodes.Where(p =>
                     File.ReadAllText(Path.Combine(".PMVS", "nodes", p, "PARNT")) == rootOf))
        {


            if (node == allNodes.Where(p => File.ReadAllText(Path.Combine(".PMVS", "nodes", p, "PARNT")) == rootOf)
                    .Last())
            {

                RecursiveLogHistory(Path.GetFileName(node), layer + 1, allNodes, new List<bool>(drawLine) { false });
            }
            else
            {
                RecursiveLogHistory(Path.GetFileName(node), layer + 1, allNodes, new List<bool>(drawLine) { true });
            }
        }

    }

    
    //generate a diff file
    private static List<string> CreateDiffFile(string fileName, List<string> oldFile, List<string> newFile)
    {

        
        List<string> notChanges = thisLCS(oldFile.ToArray(), newFile.ToArray());
        List<string> complete = new();
        complete.Add(fileName);
        int old = 0;
        int newf = 0;
        int newc = 0;
        int lcs = 0;

      Console.WriteLine(notChanges.Count);
        while (old < oldFile.Count || newf < newFile.Count || lcs < notChanges.Count)
        {
           
            if (old < oldFile.Count)
            {
                if (lcs == notChanges.Count)
                {
                    complete.Add(old+":-:");
                    old++;
                }
                else
                {
                    Console.WriteLine(notChanges[lcs]+" "+oldFile[old]);
                    while (oldFile[old] != notChanges[lcs])
                    {
                       
                        complete.Add(old + ":-:");
                        old++;
                        if (old >= oldFile.Count) break;

                    }
                }
               
            }
            if (newf < newFile.Count)
            {
                if (lcs==notChanges.Count)
                {
                    complete.Add(newc+":+:"+newFile[newf]);
                    newf++;
                    break;
                }
                
                while (newFile[newf] != notChanges[lcs])
                {
                    complete.Add(newc+":+:"+newFile[newf]);
                    newf++;
                    if (newf >= newFile.Count) break;
                    
                }
                
            }

            if (old < oldFile.Count && newf < newFile.Count && oldFile[old] == notChanges[lcs] &&
                newFile[newf] == notChanges[lcs])
            {
                
                lcs++;
                old++;
                newf++;
                newc = lcs;
                
                
                
            }

           
           
        }


        return complete;


    }

    //recovery of file using diff file
    private static List<string> RecoveryFile(List<string> oldFile, List<string> recoveryFile)
    {
        List<string> NewFile = new();
        int actLine = 0;
        int nextLine = 0;
        int recoveryLine = 0;
        

        while (actLine < oldFile.Count || recoveryLine < recoveryFile.Count)
        {
            while (nextLine <= actLine)
            {

                if (recoveryLine < recoveryFile.Count)
                {
                    string[] line;
                    do
                    {

                        line = recoveryFile[recoveryLine].Split(":");
                        if (line.Length < 2)
                        {
                            recoveryLine++;
            
                        }
                    } while (line.Length < 2 && recoveryLine < recoveryFile.Count);


                    nextLine = int.Parse(line[0]);
                    if (actLine >= nextLine)
                    {
                        char action = line[1][0];
                  
                        if (action == '+')
                        {
                            string content = new string("");

                            foreach (var con in line.Skip(2))
                            {
                                content += con;
                            }

                            NewFile.Add(content);
                        }

                        if (action == '-')
                        {
                           
                            actLine++;

                        }

                        recoveryLine++;



                    }
                    else
                    {
                        break;
                    }

                }
                else
                {
                    recoveryLine++;
                    nextLine = oldFile.Count;
                    break;
                }
            }

            while (actLine < nextLine)
            {
                if (actLine < oldFile.Count)
                {
                    NewFile.Add(oldFile[actLine]);
                }

                actLine++;
            }
        }

        return NewFile;




    }


    //

    static void Main(string[] args)
    {

        // Status spinner for work
 
        CommandDictionary(args);
    }
    //



}
