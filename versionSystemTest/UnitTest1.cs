using versionSystem;

namespace versionSystemTest;
[Collection("directoryaccess")]
public class UnitTest1
{
    [Fact]
    public void Initialize()
    {
        Program.InitializeProject();
        Assert.True(Directory.Exists(".PMVS"));
    }

    [Fact]
    public void Remove()
    {
        Program.InitializeProject();
        Program.Remove();
        Assert.False(Directory.Exists(".PMVS"));
    }
}