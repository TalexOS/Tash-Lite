namespace TashLite.Commands;

public interface ICommand
{
    string Name { get; }
    void Execute(ReadOnlySpan<string> args, ShellContext context);
}