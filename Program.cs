using TashLite;
using TashLite.Commands;

var context = new ShellContext();
//コマンドを追加したときにココに追加する
var registry = new CommandRegistry([
    new CdCommand(),
    new LsCommand(),
    new ExitCommand()
]);
//初期状態を表示
Console.WriteLine("Talex Shell V0.0.1");
while (context.IsRunning)
{
    Console.Write($"Tash:{context.CurrentDirectory}> ");
    var line = Console.ReadLine();

    //CIのパイプ入力時やEOFでnullが返すと無限ループになるの防止
    if (line is null)
    {
        break;
    }

    var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (parts is not [var command, .. var commandArgs])
    {
        continue;
    }

    try
    {
        if (!registry.TryExecute(command, commandArgs, context))
        {
            Console.WriteLine($"Command not found: {command}");
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
    }
}