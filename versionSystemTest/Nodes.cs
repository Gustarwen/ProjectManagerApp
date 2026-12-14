using System.Security.Cryptography;
using System.Text;

namespace versionSystemTest;
using versionSystem;
[Collection("DirectoryUsingFunctions")]
public class Nodes
{

  public void CreateNode()
  {
    Directory.CreateDirectory("CreateNode");
    Directory.SetCurrentDirectory("CreateNode");
    Program.InitializeProject();
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    Assert.Equal(2,Directory.GetDirectories(Path.Combine(".PMVS","nodes")).Length);
    Directory.Delete(Directory.GetCurrentDirectory(),true);
  }
  
  public void AddFilesToNode()
  {
    Directory.CreateDirectory("AddFilesToNode");
    Directory.SetCurrentDirectory("AddFilesToNode");
    Program.ProjectRoot = Directory.GetCurrentDirectory();
    
    Program.InitializeProject();
    File.WriteAllText(Path.Combine("FirstFile"), "FirstNode");
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    versionSystem.Nodes.AddFiles(new[] {"."}.ToList());
    Assert.Equal(1,Directory.GetFiles(Path.Combine(".PMVS","objects")).Length);
    Directory.SetCurrentDirectory("..");
    Directory.Delete("AddFilesToNode");

  }
  public void CloseNode()
  {
    Directory.CreateDirectory("CloseNode");
    Directory.SetCurrentDirectory("CloseNode");
  
    Program.ProjectRoot = Directory.GetCurrentDirectory();
    File.WriteAllText(Path.Combine("FirstFile"), "something");
    
    Program.InitializeProject();
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    versionSystem.Nodes.CreateNode(new []{"SecondNode"});
    versionSystem.Nodes.CreateNode(new []{"SecondNode"});
    versionSystem.Nodes.AddFiles(new[] {"."}.ToList());
    versionSystem.Commits.CreateCommit(new[] { "first commit" });
    File.WriteAllText(Path.Combine("FirstFile"), "something2");
    
    versionSystem.Commits.CreateCommit(new[] { "second commit" });
    File.WriteAllText(Path.Combine("FirstFile"), "something3");
    versionSystem.Commits.CreateCommit(new[] { "second commit" });
    Assert.Equal(3,Directory.GetFiles(Path.Combine(".PMVS","objects")).Length);
    versionSystem.Nodes.CloseNode("FirstNode");
    Assert.Equal(4,Directory.GetFiles(Path.Combine(".PMVS","objects")).Length);
    Assert.True(File.Exists(Path.Combine( ".PMVS","nodes", Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("FirstNode"))),"closed")));
    
    Directory.SetCurrentDirectory("..");
    Directory.Delete("AddFilesToNode");
  }

  public void JoinNodes()
  {
    //Arrange
    Directory.CreateDirectory("AddFilesToNode");
    Directory.SetCurrentDirectory("AddFilesToNode");
    Program.ProjectRoot = Directory.GetCurrentDirectory();
    
    Program.InitializeProject();
    File.WriteAllText(Path.Combine("FirstFile"), "FirstNode");
    //Act
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    versionSystem.Nodes.CreateNode(new []{"SecondNode"});
    versionSystem.Nodes.CreateNode(new []{"SecondNode"});
    versionSystem.Nodes.CreateNode(new []{"ThirdNode"});
    versionSystem.Nodes.AddFiles(new[] {"."}.ToList());
    versionSystem.Nodes.CloseNode("ThirdNode");
    versionSystem.Nodes.CloseNode("SecondNode");
    versionSystem.Nodes.JoinNodes("SecondNode","ThirdNode");
    //Assert
    Assert.Equal(2,File.ReadAllLines(Path.Combine(".PMVS","nodes",Program.ByteArrayToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes("FirstNode"))),"files")).Length);
    
    
    Assert.Equal(1,Directory.GetFiles(Path.Combine(".PMVS","objects")).Length);
    Directory.SetCurrentDirectory("..");
    Directory.Delete("AddFilesToNode");
  }
  

}