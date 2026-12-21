using DoenaSoft.AbstractionLayer.IOServices;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SIO = System.IO;
namespace DoenaSoft.AbstractionLayer.IO.Default.Tests.Mocks;

internal sealed class MockFile : IFile
{
    private readonly MockIOServices _ioServices;

    public MockFile(MockIOServices ioServices)
    {
        _ioServices = ioServices;
    }

    public IIOServices IOServices => _ioServices;

    public bool Exists(string fileName)
    {
        var fullPath = _ioServices.Path.GetFullPath(fileName);
        return _ioServices.Files.ContainsKey(fullPath);
    }

    public void SetAttributes(string fileName, SIO.FileAttributes fileAttributes)
    {
        var fullPath = _ioServices.Path.GetFullPath(fileName);
        if (_ioServices.Files.TryGetValue(fullPath, out var fileData))
        {
            fileData.Attributes = fileAttributes;
        }
        else
        {
            throw new SIO.FileNotFoundException("File not found", fileName);
        }
    }

    public void Copy(string sourceFileName, string destinationFileName, bool overwrite = true) => throw new NotImplementedException();
    public void Copy(string sourceFileName, string destinationFileName, bool overwrite, IProgress<long> progress, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public void Move(string oldFileName, string newFileName, bool overwrite = true) => throw new NotImplementedException();
    public SIO.Stream Create(string fileName) => throw new NotImplementedException();
    public void Delete(string fileName) => throw new NotImplementedException();
    public SIO.StreamWriter CreateText(string path) => throw new NotImplementedException();
    public void AppendAllLines(string path, IEnumerable<string> contents) => throw new NotImplementedException();
    public void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding) => throw new NotImplementedException();
    public void AppendAllText(string path, string contents) => throw new NotImplementedException();
    public void AppendAllText(string path, string contents, Encoding encoding) => throw new NotImplementedException();
    public SIO.StreamWriter AppendText(string path) => throw new NotImplementedException();
    public SIO.FileAttributes GetAttributes(string path) => throw new NotImplementedException();
    public DateTime GetCreationTime(string path) => throw new NotImplementedException();
    public DateTime GetCreationTimeUtc(string path) => throw new NotImplementedException();
    public DateTime GetLastAccessTime(string path) => throw new NotImplementedException();
    public DateTime GetLastAccessTimeUtc(string path) => throw new NotImplementedException();
    public DateTime GetLastWriteTime(string path) => throw new NotImplementedException();
    public DateTime GetLastWriteTimeUtc(string path) => throw new NotImplementedException();
    public SIO.Stream Open(string path, SIO.FileMode mode) => throw new NotImplementedException();
    public SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access) => throw new NotImplementedException();
    public SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access, SIO.FileShare share) => throw new NotImplementedException();
    public SIO.Stream OpenRead(string path) => throw new NotImplementedException();
    public SIO.StreamReader OpenText(string path) => throw new NotImplementedException();
    public SIO.Stream OpenWrite(string path) => throw new NotImplementedException();
    public byte[] ReadAllBytes(string path) => throw new NotImplementedException();
    public string[] ReadAllLines(string path) => throw new NotImplementedException();
    public string[] ReadAllLines(string path, Encoding encoding) => throw new NotImplementedException();
    public string ReadAllText(string path) => throw new NotImplementedException();
    public string ReadAllText(string path, Encoding encoding) => throw new NotImplementedException();
    public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName) => throw new NotImplementedException();
    public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors) => throw new NotImplementedException();
    public void SetCreationTime(string path, DateTime creationTime) => throw new NotImplementedException();
    public void SetCreationTimeUtc(string path, DateTime creationTimeUtc) => throw new NotImplementedException();
    public void SetLastAccessTime(string path, DateTime lastAccessTime) => throw new NotImplementedException();
    public void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc) => throw new NotImplementedException();
    public void SetLastWriteTime(string path, DateTime lastWriteTime) => throw new NotImplementedException();
    public void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc) => throw new NotImplementedException();
    public void WriteAllBytes(string path, byte[] bytes) => throw new NotImplementedException();
    public void WriteAllLines(string path, IEnumerable<string> contents) => throw new NotImplementedException();
    public void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding) => throw new NotImplementedException();
    public void WriteAllLines(string path, string[] contents) => throw new NotImplementedException();
    public void WriteAllLines(string path, string[] contents, Encoding encoding) => throw new NotImplementedException();
    public void WriteAllText(string path, string contents) => throw new NotImplementedException();
    public void WriteAllText(string path, string contents, Encoding encoding) => throw new NotImplementedException();
    public SIO.Stream Create(string path, int bufferSize) => throw new NotImplementedException();
    public SIO.Stream Create(string path, int bufferSize, SIO.FileOptions options) => throw new NotImplementedException();
    public void Encrypt(string path) => throw new NotImplementedException();
    public void Decrypt(string path) => throw new NotImplementedException();
    public IEnumerable<string> ReadLines(string path) => throw new NotImplementedException();
    public IEnumerable<string> ReadLines(string path, Encoding encoding) => throw new NotImplementedException();
    public void AppendAllBytes(string path, byte[] bytes) => throw new NotImplementedException();
    public void AppendAllBytes(string path, ReadOnlySpan<byte> bytes) => throw new NotImplementedException();
    public Task AppendAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public void AppendAllText(string path, ReadOnlySpan<char> contents) => throw new NotImplementedException();
    public void AppendAllText(string path, ReadOnlySpan<char> contents, Encoding encoding) => throw new NotImplementedException();
    public Task AppendAllTextAsync(string path, string contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget) => throw new NotImplementedException();
    public IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget) => throw new NotImplementedException();
    public SIO.FileAttributes GetAttributes(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public void SetAttributes(SafeFileHandle fileHandle, SIO.FileAttributes fileAttributes) => throw new NotImplementedException();
    public DateTime GetCreationTime(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public DateTime GetCreationTimeUtc(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public DateTime GetLastAccessTime(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public DateTime GetLastAccessTimeUtc(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public DateTime GetLastWriteTime(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public DateTime GetLastWriteTimeUtc(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public void SetCreationTime(SafeFileHandle fileHandle, DateTime creationTime) => throw new NotImplementedException();
    public void SetCreationTimeUtc(SafeFileHandle fileHandle, DateTime creationTimeUtc) => throw new NotImplementedException();
    public void SetLastAccessTime(SafeFileHandle fileHandle, DateTime lastAccessTime) => throw new NotImplementedException();
    public void SetLastAccessTimeUtc(SafeFileHandle fileHandle, DateTime lastAccessTimeUtc) => throw new NotImplementedException();
    public void SetLastWriteTime(SafeFileHandle fileHandle, DateTime lastWriteTime) => throw new NotImplementedException();
    public void SetLastWriteTimeUtc(SafeFileHandle fileHandle, DateTime lastWriteTimeUtc) => throw new NotImplementedException();
    public SIO.UnixFileMode GetUnixFileMode(string path) => throw new NotImplementedException();
    public SIO.UnixFileMode GetUnixFileMode(SafeFileHandle fileHandle) => throw new NotImplementedException();
    public void SetUnixFileMode(string path, SIO.UnixFileMode mode) => throw new NotImplementedException();
    public void SetUnixFileMode(SafeFileHandle fileHandle, SIO.UnixFileMode mode) => throw new NotImplementedException();
    public SIO.Stream Open(string path, SIO.FileStreamOptions options) => throw new NotImplementedException();
    public SafeFileHandle OpenHandle(string path, SIO.FileMode mode = SIO.FileMode.Open, SIO.FileAccess access = SIO.FileAccess.Read, SIO.FileShare share = SIO.FileShare.Read, SIO.FileOptions options = SIO.FileOptions.None, long preallocationSize = 0) => throw new NotImplementedException();
    public Task<byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<string[]> ReadAllLinesAsync(string path, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<string[]> ReadAllLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task<string> ReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public IAsyncEnumerable<string> ReadLinesAsync(string path, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public IAsyncEnumerable<string> ReadLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public void WriteAllBytes(string path, ReadOnlySpan<byte> bytes) => throw new NotImplementedException();
    public Task WriteAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public void WriteAllText(string path, ReadOnlySpan<char> contents) => throw new NotImplementedException();
    public void WriteAllText(string path, ReadOnlySpan<char> contents, Encoding encoding) => throw new NotImplementedException();
    public Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default) => throw new NotImplementedException();
    public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}