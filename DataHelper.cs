public static class DataHelper
{
    public static string[] GetLines(string filename)
    {
        var dir = new DirectoryInfo(".");

        while (dir.EnumerateFiles("DataHelper.cs").Any() != true)
        {
            dir = dir.Parent;
        }

        return File.ReadAllLines(Path.Combine(dir.FullName, "data", filename));
    }
}
