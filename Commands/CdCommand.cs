namespace TashLite.Commands;

public sealed class CdCommand : ICommand
{
    public string Name => "cd";

    public void Execute(ReadOnlySpan<string> args, ShellContext context)
    {
        var target = args is [var first, ..] ? first: "~";
        context.ChangeDirectory(target);
    }
}