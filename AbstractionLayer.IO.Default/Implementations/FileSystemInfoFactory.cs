using System;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Wraps <see cref="SIO.FileSystemInfo"/> instances into their matching abstraction.
/// </summary>
internal static class FileSystemInfoFactory
{
    public static IFileSystemInfo Create(IIOServices ioServices
        , SIO.FileSystemInfo actual)
        => actual switch
        {
            null => null,
            SIO.FileInfo fileInfo => new FileInfo(ioServices, fileInfo),
            SIO.DirectoryInfo directoryInfo => new FolderInfo(ioServices, directoryInfo),
            _ => throw new NotSupportedException($"Unsupported file system info type '{actual.GetType().FullName}'."),
        };
}
