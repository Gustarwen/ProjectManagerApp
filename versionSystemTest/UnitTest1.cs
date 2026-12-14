using System.Text;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using versionSystem;

namespace versionSystemTest;
[Collection("DirectoryUsingFunctions")]
public class UnitTest1
{
    [Fact]
    public void Initialize()
    {
  
        Directory.CreateDirectory("Initialize");
        Directory.SetCurrentDirectory("Initialize");
        Program.ProjectRoot =Directory.GetCurrentDirectory();
        Program.InitializeProject();
        Assert.True(Directory.Exists(".PMVS"));
        Directory.SetCurrentDirectory("..");
        Directory.Delete("Initialize",true);
    }

    [Fact]
    public void IncreaseByteArray()
    {
        byte[]byteArray =Encoding.UTF8.GetBytes("B");
        Program.IncreaseByteArrayByOne(byteArray);
        Assert.Equal('6',byteArray[0].ToString()[0]);
    }

    [Fact]
    public void Remove()
    {
        Directory.CreateDirectory("Remove");
        Directory.SetCurrentDirectory("Remove");
        Program.ProjectRoot =Directory.GetCurrentDirectory();
        versionSystem.Program.InitializeProject();
        Assert.True(Directory.Exists(".PMVS"));
        Program.Remove();
        Assert.False(Directory.Exists(".PMVS"));
        Directory.SetCurrentDirectory("..");
        Directory.Delete("Remove",true);
        
    }
}