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

namespace TashLite.Commands;

public sealed class CdCommand : ICommand
{
    public string Name => "cd";

    public void Execute(ReadOnlySpan<string> args, ShellContext context)
    {
        var target = args is [var first, ..] ? first : "~";
        if (!Path.IsPathRooted(target) &&
            target is not "~" &&
            !target.StartsWith("~/", StringComparison.Ordinal) &&
            !target.StartsWith("~\\", StringComparison.Ordinal))
        {
            target = ResolveRelativePath(target, context.CurrentDirectory);
        }

        context.ChangeDirectory(target);
    }

    private static string ResolveRelativePath(string path, string currentDirectory)
    {
        var normalizedPath = Path.GetFullPath(Path.Combine(currentDirectory, path));
        var root = Path.GetPathRoot(normalizedPath);
        if (root is null)
        {
            return normalizedPath;
        }

        var currentPath = root;
        var segments = normalizedPath[root.Length..]
            .Split([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar], StringSplitOptions.RemoveEmptyEntries);

        foreach (var segment in segments)
        {
            var matchingPath = Directory.Exists(currentPath)
                ? Directory.EnumerateDirectories(currentPath)
                    .FirstOrDefault(directory =>
                        string.Equals(Path.GetFileName(directory), segment, StringComparison.OrdinalIgnoreCase))
                : null;

            currentPath = matchingPath ?? Path.Combine(currentPath, segment);
        }

        return currentPath;
    }
}