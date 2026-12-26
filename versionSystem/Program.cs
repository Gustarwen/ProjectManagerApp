using System.Security.Cryptography;
using System.Text;
using Spectre.Console;

namespace versionSystem;
//oprav recovery je ti to jasne?
public class Program
{
    public static List<string> thisLCS(string[] a, string[] b)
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


//checks, what diffs was made in two commits


    public static string ProjectRoot = Directory.GetCurrentDirectory();

    //--init create a directory for saving versions and files
        public static void InitializeProject(string path = null)
        {



            Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS"));
            Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "objects"));
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "objects","files"),"");
            Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "commits"));

            Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "nodes"));
            Directory.CreateDirectory(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init"));
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init", "index"), "init");
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "nodes", "init", "files"), "init");
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "index"), "");
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "commits", "init"), "");
            File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "WHERE"), "init");
            if(path==null){ File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "Path"), Directory.GetCurrentDirectory());}
            else
            {
                File.WriteAllText(Path.Combine(ProjectRoot, ".PMVS", "Path"), path);
            }
            Console.WriteLine(Path.GetFullPath(ProjectRoot));


        }

    //using by --add for recursively copying files
    //node = name of node i am in currently
    //source = source of file, where is the 
    //target = where to save objects
 public static void CopyDirectory(string node, string source, string target)
    
    {
        
        if (!Directory.Exists(Path.GetRelativePath(ProjectRoot,source)))
        {
            if(File.Exists(Path.Combine(Path.GetRelativePath(ProjectRoot,source))))
            {
                try
                {
                    
                    
                    string[] fileName =
                    {
                        BitConverter.ToString(SHA256.Create().ComputeHash(File.ReadAllBytes(Path.GetRelativePath(ProjectRoot,source)))).Replace("-", "")
                            .ToLowerInvariant()
                    };
                    if (!File.Exists(Path.Combine(target, "o" + fileName[0])))
                    {
                        List<byte> newObject = new();
                        File.AppendAllLines(Path.Combine(ProjectRoot,".PMVS","objects","files"),new List<string>(){Path.GetRelativePath(ProjectRoot,Path.GetRelativePath(ProjectRoot,source))});
                        newObject.AddRange(File.ReadAllBytes(Path.GetRelativePath(ProjectRoot,source)));
                        File.WriteAllBytes(Path.Combine(ProjectRoot, ".PMVS", "objects", "o" + fileName[0]), newObject.ToArray());

                    }
                        
                    List<string> contentOfFiles =
                        File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", node, "files")).ToList();
                    if (!contentOfFiles.Contains(source)) contentOfFiles.Add(source);
                    File.WriteAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", node, "files"), contentOfFiles);
                    Console.WriteLine("File " + source + " was added.");


                }
                catch (Exception e)
                {
                    Console.WriteLine($"file {source} can't be added bcs:{e.Message} {e.StackTrace}");
                }

                return;
            }
            else
            {
                return;
            }
        }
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
                    List<byte> newObject = new();
                    File.AppendAllLines(Path.Combine(ProjectRoot,".PMVS","objects","files"),new List<string>(){target});
                    newObject.AddRange(File.ReadAllBytes(file));
                    File.WriteAllBytes(Path.Combine(ProjectRoot, ".PMVS", "objects", "o" + fileName[0]), newObject.ToArray());

                }

                List<string> contentOfFiles = File.ReadAllLines(Path.Combine(ProjectRoot, ".PMVS", "nodes", node, "files")).ToList();
                if (!contentOfFiles.Contains(file)) contentOfFiles.Add(Path.GetRelativePath(ProjectRoot,file));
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


    //converts bytes to string
   public static string ByteArrayToString(byte[] arrInput)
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
    public static void ShowHelp()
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
                                --closeNode   <node message>                             You are supposed to know node message.
                                --CommitLog   <node>                                    Will show you log from last commit of this node.
                                --merge   <file1> <file2>                               This is for nothing...for now...but you can try it. Create a diff file and normal file, and then, if the files have not same history, it will ask you what changes to keep and what lost.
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
    public static void CommandDictionary(string[] cmd)
    {
        string[] args = cmd;
        switch (args[0])
        {
            case "--help": ShowHelp(); break;
            case "--diff":
                File.WriteAllLines(Path.Combine(args[3]), DiffFiles.CreateDiffFile(args[3], File.ReadAllLines(args[1]).ToList(),
                    File.ReadAllLines(args[2]).ToList())); break;
            case "--CommitLog":
                Commits.LastCommitRecapitulation(args[1]); break;
            case "--joinCommits":
                Commits.JoinCommits(args[1], args[2]); break;
            case "--version": break;
            case "--init": InitializeProject(); break;
            case "--NodesLog":
                Commits.LogHistory(); break;
            case "--add":
                Nodes.AddFiles(args.ToList()); break;

            case "--commit":
                Commits.CreateCommit(args.ToArray());
                break;
            case "--closeNode":
                Nodes.CloseNode(args[1]); break;
            case "--joinNodes": versionSystem.Nodes.JoinNodes(args[1], args[2]); break;
            case "--merge": Commits.MergeCommit(args[1], args[2],info=>Task.FromResult(Nodes.ResulterInTerminal(info))); break;
            case "--remove": Remove(); break;
            case "--recovery": versionSystem.Commits.RecoverCommits(args.ToArray()); break;
            case "--node":
                Nodes.CreateNode(args); break;


            default: Console.WriteLine("Unknown command " + args[0]); break;
        }
    }

    //remove what --init created
    public static void Remove()
    {
        if (!Directory.Exists(Path.Combine(ProjectRoot, ".PMVS"))) return;
        Directory.Delete(Path.Combine(ProjectRoot, ".PMVS"), true);
    }

    public static void IncreaseByteArrayByOne(byte[] array)
    {
        bool add = true;
        for (int i = array.Length - 1; i > 0; i++)
        {
            array[i]++;
            if (array[i] == 0) break;
        }
    }

    

    static void Main(string[] args)
    {

        // Status spinner for work
       
 
        CommandDictionary(args);
 
    }
    //
}
