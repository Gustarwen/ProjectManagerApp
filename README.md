**Project Manager**

**About**

```
This application is here for somebody,
who want to finish his project effectively, or faster.
In short, it can (in future) help users to manage their valuable time, prevent chaotically managed files and more.

```

**How To Use It**

As we can see, there is something like a to-do list on the home page. 
In the bottom-left corner, there are settings, and on the left, there is a navigation panel.
If you want to add some attributes, simply rename the task and add a completion deadline.
In the Q&A section, you will find several examples that show what happens when you change the style in the settings.
In Canvas, you can see some nodes connected with some lines. This is useless for now, but next week, i will connect it and add it to my project.

<img width="1413" height="723" alt="image" src="https://github.com/user-attachments/assets/4aa31c39-0cf1-4d6c-ae55-88ac81ae422d" />

**How To Run**


Go to release on this page, and install new Release (ProjectManager 0.0.3)
Then open zip file and extract files from it.
Run .exe file
There will maybe pop a dialog with unknow developer message. Click on something like “More Options” and then “Run Anyway”.
In some cases, it will want to install or update dot net. Just click to download and istall it.




**VersionSystem**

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
<img width="1466" height="171" alt="image" src="https://github.com/user-attachments/assets/6c4c4610-f3c8-49c2-a4e9-49cc3766b195" />

Every node have its own list of files, its own history made by commits.
<img width="781" height="112" alt="image" src="https://github.com/user-attachments/assets/bcf2d337-4b2b-4067-8525-1eb7d3b0410b" />

Thats the point.
Every commit will be in final version, there is only one final version.
When you want to add some feature. You will, you can. Just join nodes...
<img width="1223" height="92" alt="image" src="https://github.com/user-attachments/assets/d0cbd1cb-3f62-45d5-9555-a3d2a514daff" />

Thats really good amount of informations. so.........yes.
