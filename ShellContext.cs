namespace TashLite;

public sealed class ShellContext(string? initialDirectory = null)
{
    public string CurrentDirectory { get; private set; } =
        initialDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public bool IsRunning { get; set; } = true;

    public void ChangeDirectory(string targetPath)
    {
        var resolvedPath = ResolvePath(targetPath);

        if (!Directory.Exists(resolvedPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {targetPath}");
        }

        CurrentDirectory = Path.GetFullPath(resolvedPath);
    }

    public string ResolvePath(string path) => path switch
    {
        _ when string.IsNullOrWhiteSpace(path) =>
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "~" =>
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ['~', '/' or '\\', .. var rest] =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), rest),
        _ when Path.IsPathRooted(path) => path,
        _ => Path.Combine(CurrentDirectory, path)
    };
}
