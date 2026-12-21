using DoenaSoft.AbstractionLayer.IOServices;
using System;
using System.Collections.Generic;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IO.Default.Tests.Mocks;

internal class MockPath : IPath
{
    private readonly MockIOServices _ioServices;

    public MockPath(MockIOServices ioServices)
    {
        _ioServices = ioServices;
    }

    public IIOServices IOServices => _ioServices;

    public string GetFullPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Path cannot be null or empty", nameof(path));
        }

        // Normalize path separators
        path = path.Replace('/', '\\');

        // If already absolute (contains : for drive letter or starts with \\)
        if (path.Contains(':') || path.StartsWith("\\\\"))
        {
            return SIO.Path.GetFullPath(path);
        }

        // Make it absolute by adding a dummy drive
        return SIO.Path.GetFullPath(SIO.Path.Combine("C:\\", path));
    }

    public string Combine(params string[] parts) => SIO.Path.Combine(parts);
    public string GetTempPath() => SIO.Path.GetTempPath();
    public IEnumerable<char> GetInvalidFileNameChars() => SIO.Path.GetInvalidFileNameChars();
    public IEnumerable<char> GetInvalidPathChars() => SIO.Path.GetInvalidPathChars();
    public string GetTempFileName() => SIO.Path.GetTempFileName();
    public string GetFileNameWithoutExtension(string path) => SIO.Path.GetFileNameWithoutExtension(path);
    public string GetExtension(string path) => SIO.Path.GetExtension(path);
    public string GetFolderName(string path) => SIO.Path.GetDirectoryName(path);
    public string GetFileName(string path) => SIO.Path.GetFileName(path);
    public string GetPathRoot(string path) => SIO.Path.GetPathRoot(path);
    public bool HasExtension(string path) => SIO.Path.HasExtension(path);
    public bool IsPathRooted(string path) => SIO.Path.IsPathRooted(path);
    public string ChangeExtension(string path, string extension) => SIO.Path.ChangeExtension(path, extension);
    public string GetRandomFileName() => SIO.Path.GetRandomFileName();
    public char FolderSeparatorChar => SIO.Path.DirectorySeparatorChar;
    public char AltFolderSeparatorChar => SIO.Path.AltDirectorySeparatorChar;
    public char PathSeparator => SIO.Path.PathSeparator;
    public char VolumeSeparatorChar => SIO.Path.VolumeSeparatorChar;
    public string Combine(params ReadOnlySpan<string> parts) => SIO.Path.Combine(parts);
    public string Join(params ReadOnlySpan<string> parts) => SIO.Path.Join(parts);
    public string Join(params string[] parts) => SIO.Path.Join(parts);
    public string Join(string path1, string path2) => SIO.Path.Join(path1, path2);
    public string Join(string path1, string path2, string path3) => SIO.Path.Join(path1, path2, path3);
    public string Join(string path1, string path2, string path3, string path4) => SIO.Path.Join(path1, path2, path3, path4);
    public string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2) => SIO.Path.Join(path1, path2);
    public string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3) => SIO.Path.Join(path1, path2, path3);
    public string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, ReadOnlySpan<char> path4) => SIO.Path.Join(path1, path2, path3, path4);
    public bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, Span<char> destination, out int charsWritten) => SIO.Path.TryJoin(path1, path2, destination, out charsWritten);
    public bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, Span<char> destination, out int charsWritten) => SIO.Path.TryJoin(path1, path2, path3, destination, out charsWritten);
    public bool EndsInFolderSeparator(string path) => SIO.Path.EndsInDirectorySeparator(path);
    public bool EndsInFolderSeparator(ReadOnlySpan<char> path) => SIO.Path.EndsInDirectorySeparator(path);
    public string TrimEndingFolderSeparator(string path) => SIO.Path.TrimEndingDirectorySeparator(path);
    public ReadOnlySpan<char> TrimEndingFolderSeparator(ReadOnlySpan<char> path) => SIO.Path.TrimEndingDirectorySeparator(path);
    public bool Exists(string path) => SIO.Path.Exists(path);
    public string GetFullPath(string path, string basePath) => SIO.Path.GetFullPath(path, basePath);
    public string GetRelativePath(string relativeTo, string path) => SIO.Path.GetRelativePath(relativeTo, path);
    public bool IsPathFullyQualified(string path) => SIO.Path.IsPathFullyQualified(path);
    public bool IsPathFullyQualified(ReadOnlySpan<char> path) => SIO.Path.IsPathFullyQualified(path);
    public ReadOnlySpan<char> GetFolderName(ReadOnlySpan<char> path) => SIO.Path.GetDirectoryName(path);
    public ReadOnlySpan<char> GetExtension(ReadOnlySpan<char> path) => SIO.Path.GetExtension(path);
    public ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path) => SIO.Path.GetFileName(path);
    public ReadOnlySpan<char> GetFileNameWithoutExtension(ReadOnlySpan<char> path) => SIO.Path.GetFileNameWithoutExtension(path);
    public ReadOnlySpan<char> GetPathRoot(ReadOnlySpan<char> path) => SIO.Path.GetPathRoot(path);
    public bool HasExtension(ReadOnlySpan<char> path) => SIO.Path.HasExtension(path);
    public bool IsPathRooted(ReadOnlySpan<char> path) => SIO.Path.IsPathRooted(path);
}