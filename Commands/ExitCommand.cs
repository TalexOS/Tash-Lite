namespace TashLite.Commands;

public sealed class ExitCommand : ICommand
{
    public string Name => "exit";

    public void Execute(ReadOnlySpan<string> args, ShellContext context) =>
        context.Isrunning = false;
}