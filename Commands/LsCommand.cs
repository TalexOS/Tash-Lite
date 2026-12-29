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
