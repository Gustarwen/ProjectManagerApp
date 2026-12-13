namespace versionSystemTest;
using versionSystem;
[Collection("directoryaccess")]
public class Nodes
{

  public void CreateNode()
  {
    Program.InitializeProject();
    versionSystem.Nodes.CreateNode(new []{"FirstNode"});
    Assert.Equal(2,Directory.GetDirectories(Path.Combine(".PMVS","nodes")).Length);
  }
}