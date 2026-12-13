using System.Text;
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
    public void IncreaseByteArray()
    {
        byte[]byteArray =Encoding.UTF8.GetBytes("B");
        Program.IncreaseByteArrayByOne(byteArray);
        Assert.Equal('6',byteArray[0].ToString()[0]);
    }

    [Fact]
    public void Remove()
    {
        Program.InitializeProject();
        Program.Remove();
        Assert.False(Directory.Exists(".PMVS"));
    }
}