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

using System.Diagnostics;
using System.Text.RegularExpressions;

namespace TashLite.Commands;

public static class ExternalCommandExecutor
{
    public static bool TryExecute(string command, ReadOnlySpan<string> args, ShellContext context)
    {
        var executable = ResolveExecutable(command, context);
        if (executable is null)
        {
            return false;
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = executable,
            WorkingDirectory = context.CurrentDirectory,
            UseShellExecute = false
        };

        foreach (var arg in args)
        {
            startInfo.ArgumentList.Add(ExpandEnvironmentVariables(arg));
        }

        using var process = Process.Start(startInfo);
        process?.WaitForExit();
        return true;
    }

    public static string ExpandEnvironmentVariables(string value)
    {
        var result = Regex.Replace(
            value,
            @"\$(?:env:)?([A-Za_][A-Za-z0-9_]*)|\$\{([A-Za_][A-Za-z0-9_]*)\}|%([^%]+)%",
            match =>
            {
                var name = match.Groups[1].Success
                    ? match.Groups[1].Value
                    : match.Groups[2].Success
                        ? match.Groups[2].Value
                        : match.Groups[3].Value;
                return Environment.GetEnvironmentVariable(name) ?? match.Value;
            });

        return result;
    }

    private static string? ResolveExecutable(string command, ShellContext context)
    {
        if (command.Contains('/') || command.Contains('\\') || Path.IsPathRooted(command))
        {
            var resolved = context.ResolvePath(command);
            return File.Exists(resolved) ? resolved : null;
        }

        var path = Environment.GetEnvironmentVariable("PATH");
        if (string.IsNullOrWhiteSpace(path))
        {
            return null;
        }

        var extensions = OperatingSystem.IsWindows()
            ? (Environment.GetEnvironmentVariable("PATHEXT") ?? ".COM;.EXE;.BAT;.CMD")
                .Split(';', StringSplitOptions.RemoveEmptyEntries)
            : [string.Empty];

        foreach (var directory in path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries))
        {
            foreach (var extension in extensions)
            {
                var candidate = Path.Combine(directory, command + extension);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }
}
