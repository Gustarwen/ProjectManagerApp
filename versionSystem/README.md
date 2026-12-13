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