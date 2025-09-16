using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day07 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 7;

    private class Directory
    {
        public string Name { get; set; } = "";
        public Directory? Parent { get; set; }
        public Dictionary<string, Directory> Subdirs { get; set; } = new();
        public Dictionary<string, int> Files { get; set; } = new();
        
        public int GetTotalSize()
        {
            return Files.Values.Sum() + Subdirs.Values.Sum(d => d.GetTotalSize());
        }
    }

    public override string SolvePart1()
    {
        var root = ParseFileSystem();
        var allDirs = GetAllDirectories(root);
        return allDirs.Where(d => d.GetTotalSize() <= 100000).Sum(d => d.GetTotalSize()).ToString();
    }

    public override string SolvePart2()
    {
        var root = ParseFileSystem();
        var totalSpace = 70000000;
        var neededSpace = 30000000;
        var usedSpace = root.GetTotalSize();
        var freeSpace = totalSpace - usedSpace;
        var needToFree = neededSpace - freeSpace;

        var allDirs = GetAllDirectories(root);
        var candidateDir = allDirs.Where(d => d.GetTotalSize() >= needToFree).MinBy(d => d.GetTotalSize());
        return candidateDir?.GetTotalSize().ToString() ?? "0";
    }

    private Directory ParseFileSystem()
    {
        var lines = GetInputLines();
        var root = new Directory { Name = "/" };
        var current = root;

        foreach (var line in lines)
        {
            if (line.StartsWith("$ cd"))
            {
                var dirName = line[5..];
                if (dirName == "/")
                {
                    current = root;
                }
                else if (dirName == "..")
                {
                    current = current.Parent ?? root;
                }
                else
                {
                    if (!current.Subdirs.ContainsKey(dirName))
                    {
                        current.Subdirs[dirName] = new Directory { Name = dirName, Parent = current };
                    }
                    current = current.Subdirs[dirName];
                }
            }
            else if (line.StartsWith("dir"))
            {
                var dirName = line[4..];
                if (!current.Subdirs.ContainsKey(dirName))
                {
                    current.Subdirs[dirName] = new Directory { Name = dirName, Parent = current };
                }
            }
            else if (char.IsDigit(line[0]))
            {
                var parts = line.Split(' ');
                var size = int.Parse(parts[0]);
                var fileName = parts[1];
                current.Files[fileName] = size;
            }
        }

        return root;
    }

    private List<Directory> GetAllDirectories(Directory root)
    {
        var dirs = new List<Directory> { root };
        foreach (var subdir in root.Subdirs.Values)
        {
            dirs.AddRange(GetAllDirectories(subdir));
        }
        return dirs;
    }
}