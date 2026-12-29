    namespace versionSystem;

    public class DiffFiles
    {
        //generate a diff file

        public static List<string> CreateDiffFile(string fileName, List<string> oldFile, List<string> newFile)
        {

            
            List<string> notChanges = Program.thisLCS(oldFile.ToArray(), newFile.ToArray());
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
                        complete.Add(old+":+:"+newFile[newf]);
                        newf++;
                        
                    }
                    else
                    {

                        while (newFile[newf] != notChanges[lcs])
                        {
                            complete.Add(old + ":+:" + newFile[newf]);
                            newf++;
                            if (newf >= newFile.Count) break;

                        }
                    }
                }

                if (lcs<notChanges.Count&& old < oldFile.Count && newf < newFile.Count && oldFile[old] == notChanges[lcs] &&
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

        public static List<string> RecoveryFile(List<string> oldFile, List<string> recoveryFile)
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

                            line = recoveryFile[recoveryLine].Split(":",3);
                            
                            
                            if (line.Length < 2)
                            {
                                recoveryLine++;
                                continue;

                            }
                        } while (line.Length < 2 && recoveryLine < recoveryFile.Count);

                        if (line.Length < 2) continue;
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
        //recurisvely found and create latest version from diff files

        public static List<string> BackTraceFile(string deltaFileName)
        {
            deltaFileName = Path.GetFileName(deltaFileName);

            if (deltaFileName[0] == 'o')
            {
                return File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", deltaFileName)).Skip(1).ToList();
            }

            List<string> deltaFile =
                File.ReadAllLines(Path.Combine(Program.ProjectRoot, ".PMVS", "objects", deltaFileName)).ToList();
            List<string> nextFile = BackTraceFile(deltaFile[0]);

            return DiffFiles.RecoveryFile(nextFile, deltaFile);


        }

        public static int IsSameHistory(string filename1, string filename2)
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
    }