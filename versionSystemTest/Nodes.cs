namespace versionSystemTest;
using versionSystem;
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
}