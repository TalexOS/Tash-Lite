using System.Collections.Frozen;

namespace TashLite.Commands;

public sealed class CommandRegistry(IEnumerable<ICommand> commands)
{
    private readonly FrozenDictionary<string, ICommand> _commands =
        commands.ToFrozenDictionary(cmd => cmd.Name, StringComparer.OrdinalIgnoreCase);

    public bool TryExecute(string commandName, ReadOnlySpan<string> args, ShellContext context)
    {
        if (!_commands.TryGetValue(commandName, out var command))
        {
            return false;
        }

        command.Execute(args, context);
        return true;
    }
}
