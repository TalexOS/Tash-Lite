namespace TashLite.Commands;

public sealed class LsCommand : ICommand
{
    public string Name => "ls";

    public void Execute(ReadOnlySpan<string> args, ShellContext context)
    {
        // WindowsとUnix系で標準コマンド(dir/ls)が異なるため、OS差異をなくす目的でC#標準APIで実装する
        var target = args is [var first, ..]
            ? context.ResolvePath(first)
            : context.CurrentDirectory;

        if (!Directory.Exists(target))
        {
            throw new DirectoryNotFoundException($"Directory not found: {target}");
        }

        var entries = Directory.EnumerateFileSystemEntries(target)
            .Select(Path.GetFileName)
            .OfType<string>()
            .Order(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            var fullPath = Path.Combine(target, entry);
            var isDir = Directory.Exists(fullPath);
            Console.WriteLine(isDir ? $"{entry}/" : entry);
        }
    }
}
