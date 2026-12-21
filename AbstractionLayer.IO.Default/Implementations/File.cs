using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Standard implementation of <see cref="IFile"/> for <see cref="SIO.File"/>.
/// </summary>
internal sealed class File : IOServiceItem, IFile
{
    private readonly ILogger _logger;

    public File(IIOServices ioServices
        , ILogger logger)
        : base(ioServices)
    {
        _logger = logger;
    }

    public File(IIOServices ioServices)
        : this(ioServices, null)
    {
    }

    #region IFile

    public bool Exists(string fileName)
        => SIO.File.Exists(fileName);

    public void Copy(string sourceFileName, string destinationFileName, bool overwrite)
    {
        _logger?.WriteLine($"Copy file \"{sourceFileName}\"", true);
        _logger?.WriteLine($"to        \"{destinationFileName}\"");

        SIO.File.Copy(sourceFileName, destinationFileName, overwrite);
    }

    public void Move(string oldFileName, string newFileName, bool overwrite = true)
    {
        _logger?.WriteLine($"Move file \"{oldFileName}\"", true);
        _logger?.WriteLine($"to        \"{newFileName}\"");

        if (overwrite && this.Exists(newFileName))
        {
            this.Delete(newFileName);
        }

        SIO.File.Move(oldFileName, newFileName);
    }

    public SIO.Stream Create(string fileName) => SIO.File.Create(fileName);

    public void Delete(string fileName)
    {
        _logger?.WriteLine($"Delete file \"{fileName}\"");

        SIO.File.Delete(fileName);
    }

    public void SetAttributes(string fileName, SIO.FileAttributes fileAttributes)
        => SIO.File.SetAttributes(fileName, fileAttributes);

    /// <summary>
    /// Creates or opens a file for writing UTF-8 encoded text. If the file already exists, its contents are overwritten.
    /// </summary>
    /// <param name="path">the file to be opened for writing</param>
    /// <returns>a <see cref="SIO.StreamWriter "/> that writes to the specified file using UTF-8 encoding</returns>
    public SIO.StreamWriter CreateText(string path)
        => SIO.File.CreateText(path);

    public void AppendAllLines(string path, IEnumerable<string> contents)
        => SIO.File.AppendAllLines(path, contents);

    public void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding)
        => SIO.File.AppendAllLines(path, contents, encoding);

    public void AppendAllText(string path, string contents)
        => SIO.File.AppendAllText(path, contents);

    public void AppendAllText(string path, string contents, Encoding encoding)
        => SIO.File.AppendAllText(path, contents, encoding);

    public SIO.StreamWriter AppendText(string path)
        => SIO.File.AppendText(path);

    public SIO.FileAttributes GetAttributes(string path)
        => SIO.File.GetAttributes(path);

    public DateTime GetCreationTime(string path)
        => SIO.File.GetCreationTime(path);

    public DateTime GetCreationTimeUtc(string path)
        => SIO.File.GetCreationTimeUtc(path);

    public DateTime GetLastAccessTime(string path)
        => SIO.File.GetLastAccessTime(path);

    public DateTime GetLastAccessTimeUtc(string path)
        => SIO.File.GetLastAccessTimeUtc(path);

    public DateTime GetLastWriteTime(string path)
        => SIO.File.GetLastWriteTime(path);

    public DateTime GetLastWriteTimeUtc(string path)
        => SIO.File.GetLastWriteTimeUtc(path);

    public SIO.Stream Open(string path, SIO.FileMode mode)
        => SIO.File.Open(path, mode);

    public SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access)
        => SIO.File.Open(path, mode, access);

    public SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access, SIO.FileShare share)
        => SIO.File.Open(path, mode, access, share);

    public SIO.Stream OpenRead(string path)
        => SIO.File.OpenRead(path);

    public SIO.StreamReader OpenText(string path)
        => SIO.File.OpenText(path);

    public SIO.Stream OpenWrite(string path)
        => SIO.File.OpenWrite(path);

    public byte[] ReadAllBytes(string path)
        => SIO.File.ReadAllBytes(path);

    public string[] ReadAllLines(string path)
        => SIO.File.ReadAllLines(path);

    public string[] ReadAllLines(string path, Encoding encoding)
        => SIO.File.ReadAllLines(path, encoding);

    public string ReadAllText(string path)
        => SIO.File.ReadAllText(path);

    public string ReadAllText(string path, Encoding encoding)
        => SIO.File.ReadAllText(path, encoding);

    public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
    {
        _logger?.WriteLine($"Replace file \"{destinationFileName}\"", true);
        _logger?.WriteLine($"with file    \"{sourceFileName}\"");
        _logger?.WriteLine($"backup to    \"{destinationBackupFileName}\"");

        SIO.File.Replace(sourceFileName, destinationFileName, destinationBackupFileName);
    }

    public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors)
    {
        _logger?.WriteLine($"Replace file \"{destinationFileName}\"", true);
        _logger?.WriteLine($"with file    \"{sourceFileName}\"");
        _logger?.WriteLine($"backup to    \"{destinationBackupFileName}\"");

        SIO.File.Replace(sourceFileName, destinationFileName, destinationBackupFileName, ignoreMetadataErrors);
    }

    public void SetCreationTime(string path, DateTime creationTime)
        => SIO.File.SetCreationTime(path, creationTime);

    public void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
        => SIO.File.SetCreationTimeUtc(path, creationTimeUtc);

    public void SetLastAccessTime(string path, DateTime lastAccessTime)
        => SIO.File.SetLastAccessTime(path, lastAccessTime);

    public void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
        => SIO.File.SetLastAccessTimeUtc(path, lastAccessTimeUtc);

    public void SetLastWriteTime(string path, DateTime lastWriteTime)
        => SIO.File.SetLastWriteTime(path, lastWriteTime);

    public void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
        => SIO.File.SetLastWriteTimeUtc(path, lastWriteTimeUtc);

    public void WriteAllBytes(string path, byte[] bytes)
        => SIO.File.WriteAllBytes(path, bytes);

    public void WriteAllLines(string path, IEnumerable<string> contents)
        => SIO.File.WriteAllLines(path, contents);

    public void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding)
        => SIO.File.WriteAllLines(path, contents, encoding);

    public void WriteAllLines(string path, string[] contents)
        => SIO.File.WriteAllLines(path, contents);

    public void WriteAllLines(string path, string[] contents, Encoding encoding)
        => SIO.File.WriteAllLines(path, contents, encoding);

    public void WriteAllText(string path, string contents)
        => SIO.File.WriteAllText(path, contents);

    public void WriteAllText(string path, string contents, Encoding encoding)
        => SIO.File.WriteAllText(path, contents, encoding);

    public SIO.Stream Create(string path, int bufferSize)
        => SIO.File.Create(path, bufferSize);

    public SIO.Stream Create(string path, int bufferSize, SIO.FileOptions options)
        => SIO.File.Create(path, bufferSize, options);

    public void Encrypt(string path)
        => SIO.File.Encrypt(path);

    public void Decrypt(string path)
        => SIO.File.Decrypt(path);

    public IEnumerable<string> ReadLines(string path)
        => SIO.File.ReadLines(path);

    public IEnumerable<string> ReadLines(string path, Encoding encoding)
        => SIO.File.ReadLines(path, encoding);

#if NET
    public void AppendAllBytes(string path, byte[] bytes)
        => SIO.File.AppendAllBytes(path, bytes);

    public void AppendAllBytes(string path, ReadOnlySpan<byte> bytes)
        => SIO.File.AppendAllBytes(path, bytes);

    public Task AppendAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllBytesAsync(path, bytes, cancellationToken);

    public Task AppendAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllBytesAsync(path, bytes, cancellationToken);

    public Task AppendAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllLinesAsync(path, contents, cancellationToken);

    public Task AppendAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllLinesAsync(path, contents, encoding, cancellationToken);

    public void AppendAllText(string path, ReadOnlySpan<char> contents)
        => SIO.File.AppendAllText(path, contents);

    public void AppendAllText(string path, ReadOnlySpan<char> contents, Encoding encoding)
        => SIO.File.AppendAllText(path, contents, encoding);

    public Task AppendAllTextAsync(string path, string contents, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllTextAsync(path, contents, cancellationToken);

    public Task AppendAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllTextAsync(path, contents, encoding, cancellationToken);

    public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllTextAsync(path, contents, cancellationToken);

    public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.AppendAllTextAsync(path, contents, encoding, cancellationToken);

    public IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget)
    {
        _logger?.WriteLine($"Create symbolic link \"{path}\"", true);
        _logger?.WriteLine($"to                   \"{pathToTarget}\"");

        return FileSystemInfoFactory.Create(this.IOServices, SIO.File.CreateSymbolicLink(path, pathToTarget));
    }

    public IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget)
        => FileSystemInfoFactory.Create(this.IOServices, SIO.File.ResolveLinkTarget(linkPath, returnFinalTarget));

    public SIO.FileAttributes GetAttributes(SafeFileHandle fileHandle)
        => SIO.File.GetAttributes(fileHandle);

    public void SetAttributes(SafeFileHandle fileHandle, SIO.FileAttributes fileAttributes)
        => SIO.File.SetAttributes(fileHandle, fileAttributes);

    public DateTime GetCreationTime(SafeFileHandle fileHandle)
        => SIO.File.GetCreationTime(fileHandle);

    public DateTime GetCreationTimeUtc(SafeFileHandle fileHandle)
        => SIO.File.GetCreationTimeUtc(fileHandle);

    public DateTime GetLastAccessTime(SafeFileHandle fileHandle)
        => SIO.File.GetLastAccessTime(fileHandle);

    public DateTime GetLastAccessTimeUtc(SafeFileHandle fileHandle)
        => SIO.File.GetLastAccessTimeUtc(fileHandle);

    public DateTime GetLastWriteTime(SafeFileHandle fileHandle)
        => SIO.File.GetLastWriteTime(fileHandle);

    public DateTime GetLastWriteTimeUtc(SafeFileHandle fileHandle)
        => SIO.File.GetLastWriteTimeUtc(fileHandle);

    public void SetCreationTime(SafeFileHandle fileHandle, DateTime creationTime)
        => SIO.File.SetCreationTime(fileHandle, creationTime);

    public void SetCreationTimeUtc(SafeFileHandle fileHandle, DateTime creationTimeUtc)
        => SIO.File.SetCreationTimeUtc(fileHandle, creationTimeUtc);

    public void SetLastAccessTime(SafeFileHandle fileHandle, DateTime lastAccessTime)
        => SIO.File.SetLastAccessTime(fileHandle, lastAccessTime);

    public void SetLastAccessTimeUtc(SafeFileHandle fileHandle, DateTime lastAccessTimeUtc)
        => SIO.File.SetLastAccessTimeUtc(fileHandle, lastAccessTimeUtc);

    public void SetLastWriteTime(SafeFileHandle fileHandle, DateTime lastWriteTime)
        => SIO.File.SetLastWriteTime(fileHandle, lastWriteTime);

    public void SetLastWriteTimeUtc(SafeFileHandle fileHandle, DateTime lastWriteTimeUtc)
        => SIO.File.SetLastWriteTimeUtc(fileHandle, lastWriteTimeUtc);

    public SIO.UnixFileMode GetUnixFileMode(string path)
        => SIO.File.GetUnixFileMode(path);

    public SIO.UnixFileMode GetUnixFileMode(SafeFileHandle fileHandle)
        => SIO.File.GetUnixFileMode(fileHandle);

    public void SetUnixFileMode(string path, SIO.UnixFileMode mode)
        => SIO.File.SetUnixFileMode(path, mode);

    public void SetUnixFileMode(SafeFileHandle fileHandle, SIO.UnixFileMode mode)
        => SIO.File.SetUnixFileMode(fileHandle, mode);

    public SIO.Stream Open(string path, SIO.FileStreamOptions options)
        => SIO.File.Open(path, options);

    public SafeFileHandle OpenHandle(string path, SIO.FileMode mode = SIO.FileMode.Open, SIO.FileAccess access = SIO.FileAccess.Read, SIO.FileShare share = SIO.FileShare.Read, SIO.FileOptions options = SIO.FileOptions.None, long preallocationSize = 0)
        => SIO.File.OpenHandle(path, mode, access, share, options, preallocationSize);

    public Task<byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = default)
        => SIO.File.ReadAllBytesAsync(path, cancellationToken);

    public Task<string[]> ReadAllLinesAsync(string path, CancellationToken cancellationToken = default)
        => SIO.File.ReadAllLinesAsync(path, cancellationToken);

    public Task<string[]> ReadAllLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.ReadAllLinesAsync(path, encoding, cancellationToken);

    public Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default)
        => SIO.File.ReadAllTextAsync(path, cancellationToken);

    public Task<string> ReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.ReadAllTextAsync(path, encoding, cancellationToken);

    public IAsyncEnumerable<string> ReadLinesAsync(string path, CancellationToken cancellationToken = default)
        => SIO.File.ReadLinesAsync(path, cancellationToken);

    public IAsyncEnumerable<string> ReadLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.ReadLinesAsync(path, encoding, cancellationToken);

    public void WriteAllBytes(string path, ReadOnlySpan<byte> bytes)
        => SIO.File.WriteAllBytes(path, bytes);

    public Task WriteAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllBytesAsync(path, bytes, cancellationToken);

    public Task WriteAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllBytesAsync(path, bytes, cancellationToken);

    public Task WriteAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllLinesAsync(path, contents, cancellationToken);

    public Task WriteAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllLinesAsync(path, contents, encoding, cancellationToken);

    public void WriteAllText(string path, ReadOnlySpan<char> contents)
        => SIO.File.WriteAllText(path, contents);

    public void WriteAllText(string path, ReadOnlySpan<char> contents, Encoding encoding)
        => SIO.File.WriteAllText(path, contents, encoding);

    public Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllTextAsync(path, contents, cancellationToken);

    public Task WriteAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllTextAsync(path, contents, encoding, cancellationToken);

    public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllTextAsync(path, contents, cancellationToken);

    public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default)
        => SIO.File.WriteAllTextAsync(path, contents, encoding, cancellationToken);
#endif

    #endregion
}