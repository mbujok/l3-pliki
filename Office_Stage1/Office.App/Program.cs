using Office.Lib;
using Testably.Abstractions;
using OfficeModel = Office.Lib.Office;

var fs = new RealFileSystem();
string path = fs.Path.Combine(fs.Path.GetTempPath(), "office-demo-" + Guid.NewGuid().ToString("N"));
var office = new OfficeModel(fs, path);
try
{
    office.CreateEntity(1);
    office.AddComponent(1, new Name("Anna"));
    office.AddComponent(1, new Department("IT"));
    Console.WriteLine(fs.Path.GetFileName(office.GetPath(1)));
    Console.WriteLine(fs.File.ReadAllText(office.GetPath(1)));
    office.RemoveComponent<Department>(1);
    Console.WriteLine(fs.Path.GetFileName(office.GetPath(1)));
    Console.WriteLine(fs.File.ReadAllText(office.GetPath(1)));
}
finally
{
    fs.Directory.Delete(path, recursive: true);
}
