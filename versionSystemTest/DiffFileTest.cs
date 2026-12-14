using Xunit.Abstractions;

namespace versionSystemTest;
using versionSystem;
[Collection("DirectoryUsingFunctions")]
public class DiffFileTest
{
    private readonly ITestOutputHelper _output;

    public DiffFileTest(ITestOutputHelper output)
    {
        _output = output;
    }

    [Theory]
    [InlineData(new string[] { }, new string[] { },new string[] { })]
    [InlineData(new string[] { }, new string[] { "a", "b", "c" },new string[] { "0:+:a", "0:+:b", "0:+:c" })]
    [InlineData(new string[] { "a", "b", "c" }, new string[] { },new string[] { "0:-:", "1:-:", "2:-:" })]
    [InlineData(new string[] { "a", "b", "c" }, new string[] { "a", "b", "c" },new string[] { })]
    [InlineData(new string[] { }, new string[] { },new string[] { })]

    public void CreatingDiffFiles(string[] a, string[] b,string[] eq)
    {
        Directory.CreateDirectory("test");
        Program.ProjectRoot = "test";
        var diffFIle = DiffFiles.CreateDiffFile("something", a.ToList(), b.ToList());
        


        Assert.Equal(Math.Abs(b.Length - a.Length) + 1, diffFIle.Count);
        Assert.Equal("something", diffFIle[0]);
        for (int i = 1; i < diffFIle.Count; i++)
        {
            Assert.Equal(eq[i-1], diffFIle[i]);
            
        }
        Directory.Delete("test",true);
        

}
    [Theory]
    [InlineData(new string[]{"a","b","c"}, new string[]{"a","b","c","c","c"})]
    [InlineData(new string[]{"a","b","c"}, new string[]{"a","b","c"})]
    [InlineData(new string[]{"a","b","c"}, new string[]{})]
    [InlineData(new string[]{}, new string[]{"1:+: a", "- b", "@@ c"})]
    public void RecoveryFiles(string[] a,string[] b)
    {

        List<string> c = DiffFiles.CreateDiffFile("something", a.ToList(), b.ToList()).Skip(1).ToList();
        List<string> control = DiffFiles.RecoveryFile(a.ToList(), c.ToList());
        Assert.Equal(b, control);

    }


}