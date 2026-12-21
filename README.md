**What is Version System**
My version system is little bit different from normal version system like git. Why?
Bcs my version system don't have branches. Instead of branches i have Nodes.
Every node have its own list of commits, every commit describes changes made in files.
So yah, anatomy of my project manager is little bit different from git.
**How can you install it?**
1.  install .zip file
2.  extract it
3.  go into the folder you just extracted
4.  right click
5.  open in terminal
6. put this command into the terminal ```./versionSystem --initialize```
7. now, as you can see, you will see the .PMVS file inside this directory
**what if i want use this outside file where it is installed?**
1.  copy absolute path of this file
2.  from every path, where you want initialize project call {path you copied}/.versionSystem --help
3.  --help will show you commands, you can use

**How to use version system**

If you successfully runned this super version system in your terminal, congratulation.
Now you can use version system.
Version system creates his own file named .PMVS whenever you type --init argument.
It will be created in folder, where you are currently.
Then, you can start create nodes. Start by --node [name of node] argument. When it writes "Node created" you have node.
You can create commits for each node.
I wont write there all commands, they are writed in --help argument. Just read it.

**Concept**

Where are branches? They arent here. Thats the concept. 
My concept run on nodes. Its a tree.
Every node have its own list of files, its own history made by commits.
Thats the point.
Every commit will be in final version, there is only one final version.
When you want to add some feature. You will, you can. Just join commits...
Thats really good amount of informations. so.........yes.
