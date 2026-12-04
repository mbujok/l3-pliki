using Office.Lib;
using Testably.Abstractions.Testing;
using Xunit;
using OfficeModel = Office.Lib.Office;

namespace Office.Tests;

#if STAGE1
public class Stage1Tests
{
    private readonly MockFileSystem fs = new();
    private readonly OfficeModel office;
    public Stage1Tests()
    {
        office = new OfficeModel(fs, fs.Path.Combine(fs.Path.GetTempPath(), "office"));
        office.CreateEntity(1);
    }

    [Fact]
    public void ReadValue_FirstMatch_AndMissing()
    {
        string path = office.GetPath(1);
        fs.File.WriteAllLines(path, new[] { "# c1=no", "c10=wrong", "c1=a=b", "c1=later", "c3=" });
        Assert.Equal("a=b", office.ReadValue(path, 1));
        Assert.Equal("", office.ReadValue(path, 3));
        Assert.Null(office.ReadValue(path, 2));
    }

    [Fact]
    public void WriteValue_UpdatesInPlace_PreservesComments()
    {
        string path = office.GetPath(1);
        fs.File.WriteAllLines(path, new[] { "# comment", "c1=old", "c10=other", "", "# end" });
        office.WriteValue(path, 1, "new");
        Assert.Equal(new[] { "# comment", "c1=new", "c10=other", "", "# end" }, fs.File.ReadAllLines(path));
        Assert.Equal(path, office.GetPath(1));
    }

    [Fact]
    public void WriteValue_AppendsAndRemoves()
    {
        string path = office.GetPath(1);
        fs.File.WriteAllLines(path, new[] { "# comment", "c1=old" });
        office.WriteValue(path, 3, "IT");
        Assert.Equal(new[] { "# comment", "c1=old", "c3=IT" }, fs.File.ReadAllLines(path));
        office.WriteValue(path, 1, null);
        office.WriteValue(path, 2, null);
        Assert.Equal(new[] { "# comment", "c3=IT" }, fs.File.ReadAllLines(path));
    }

    [Fact]
    public void AddComponent_RenamesAndWrites()
    {
        string old = office.GetPath(1);
        fs.File.WriteAllText(old, "# comment");
        office.AddComponent(1, new Department("IT"));
        office.AddComponent(1, new Name("Anna"));
        string path = office.GetPath(1);
        Assert.False(fs.File.Exists(old));
        Assert.Equal("1_c1c3.ecs", fs.Path.GetFileName(path));
        Assert.Equal(new[] { "# comment", "c3=IT", "c1=Anna" }, fs.File.ReadAllLines(path));
        Assert.Throws<InvalidOperationException>(() => office.AddComponent(1, new Name("Other")));
        Assert.Equal("Anna", office.ReadValue(path, 1));
    }

    [Fact]
    public void RemoveComponent_RenamesAndDeletesLine()
    {
        office.AddComponent(1, new Name("Anna"));
        office.AddComponent(1, new Department("IT"));
        string old = office.GetPath(1);
        Assert.True(office.RemoveComponent<Name>(1));
        string path = office.GetPath(1);
        Assert.Equal("1_c3.ecs", fs.Path.GetFileName(path));
        Assert.False(fs.File.Exists(old));
        Assert.Equal(new[] { "c3=IT" }, fs.File.ReadAllLines(path));
        Assert.False(office.RemoveComponent<Name>(1));
        Assert.True(office.RemoveComponent<Department>(1));
        Assert.Equal("1_.ecs", fs.Path.GetFileName(office.GetPath(1)));
        Assert.Empty(fs.File.ReadAllLines(office.GetPath(1)));
    }

    [Fact]
    public void MissingEntity_Throws()
    {
        Assert.Throws<EntityNotFoundException>(() => office.AddComponent(999, new Name("A")));
        Assert.Throws<EntityNotFoundException>(() => office.RemoveComponent<Name>(999));
    }
}
#endif
