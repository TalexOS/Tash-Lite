/*
 * MIT License
 *
 * Copyright (c) 2026 TalexOS Project
 *
 * Permission is hereby granted, free of charge, to any person obtaining a copy
 * of this software and associated documentation files (the "Software"), to deal
 * in the Software without restriction, including without limitation the rights
 * to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
 * copies of the Software, and to permit persons to whom the Software is
 * furnished to do so, subject to the following conditions:
 *
 * The above copyright notice and this permission notice shall be included in all
 * copies or substantial portions of the Software.
 *
 * THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
 * IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
 * FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
 * AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
 * LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
 * OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
 * SOFTWARE.
 */

using TashLite;
using TashLite.Commands;

var context = new ShellContext();
//コマンドを追加したときにココに追加する
var registry = new CommandRegistry([
    new CatCommand(),
    new ReadCommand(),
    new CdCommand(),
    new DirCommand(),
    new GetlocationCommand(),
    new PwdCommand(),
    new LsCommand(),
    new ExitCommand()
]);
//初期状態を表示
    Console.WriteLine("TalexShell Lite V0.1.0");
    Console.WriteLine("Copyright (C) TalexOS. All rights reserved.");
    Console.WriteLine("Licensed under the MIT License.");
    Console.WriteLine("");


string[] SplitArguments(string input)
{
    var result = new List<string>();
    var current = new System.Text.StringBuilder();
    var inQuotes = false;

    foreach (var character in input)
    {
        if (character == '"')
        {
            inQuotes = !inQuotes;
        }
        else if (char.IsWhiteSpace(character) && !inQuotes)
        {
            if (current.Length > 0)
            {
                result.Add(current.ToString());
                current.Clear();
            }
        }
        else
        {
            current.Append(character);
        }
    }

    if (current.Length > 0)
    {
        result.Add(current.ToString());
    }

    return [.. result];
}

while (context.IsRunning)
{
    Console.Write($"Tash {context.CurrentDirectory}> ");
    var line = Console.ReadLine();

    //CIのパイプ入力時やEOFでnullが返すと無限ループになるの防止
    if (line is null)
    {
        break;
    }

    var expandedLine = ExternalCommandExecutor.ExpandEnvironmentVariables(line);
    var parts = SplitArguments(expandedLine);
    if (parts is not [var command, .. var commandArgs])
    {
        continue;
    }

    try
    {
        if (!registry.TryExecute(command, commandArgs, context))
        {
            if (!ExternalCommandExecutor.TryExecute(command, commandArgs, context))
            {
                Console.WriteLine($"Command not found: {command}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.Error.WriteLine($"Error: {ex.Message}");
    }
}