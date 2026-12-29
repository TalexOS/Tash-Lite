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
 
namespace TashLite;

public sealed class ShellContext(string? initialDirectory = null)
{
    public string CurrentDirectory { get; private set; } =
        initialDirectory ?? Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    public bool IsRunning { get; set; } = true;

    public void ChangeDirectory(string targetPath)
    {
        var resolvedPath = ResolvePath(targetPath);

        if (!Directory.Exists(resolvedPath))
        {
            throw new DirectoryNotFoundException($"Directory not found: {targetPath}");
        }

        CurrentDirectory = Path.GetFullPath(resolvedPath);
    }

    public string ResolvePath(string path) => path switch
    {
        _ when string.IsNullOrWhiteSpace(path) =>
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        "~" =>
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ['~', '/' or '\\', .. var rest] =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), rest),
        _ when Path.IsPathRooted(path) => path,
        _ => Path.Combine(CurrentDirectory, path)
    };
}
