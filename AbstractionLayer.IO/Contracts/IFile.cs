using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate file concerns from an concrete implementation.
/// </summary>
public interface IFile : IIOServiceItem
{
    /// <summary>
    /// Returns whether a file exists.
    /// </summary>
    /// <param name="fileName">The file name</param>
    /// <returns></returns>
    bool Exists(string fileName);

    /// <summary>
    /// Copies a file.
    /// </summary>
    /// <param name="sourceFileName">Name of the source file</param>
    /// <param name="destinationFileName">Name of the target file</param>
    /// <param name="overwrite">Whether an existing target file shall be overwritten</param>
    void Copy(string sourceFileName, string destinationFileName, bool overwrite = true);

    /// <summary>
    /// Copies a file in chunks, so that the copy can be observed and cancelled while it is running.
    /// The content is first written to a temporary file next to the target and only moved over the target once it is complete.
    /// A cancelled or failed copy therefore never leaves a truncated target file and keeps an existing target file intact.
    /// </summary>
    /// <param name="sourceFileName">Name of the source file</param>
    /// <param name="destinationFileName">Name of the target file</param>
    /// <param name="overwrite">Whether an existing target file shall be overwritten</param>
    /// <param name="progress">Receives the number of bytes copied so far after every chunk; may be null</param>
    /// <param name="cancellationToken">Cancels the copy between two chunks</param>
    /// <exception cref="OperationCanceledException">The copy was cancelled; the temporary file has been removed</exception>
    /// <exception cref="SIO.IOException">The target exists and <paramref name="overwrite"/> is false, or an I/O error occurred</exception>
    void Copy(string sourceFileName, string destinationFileName, bool overwrite, IProgress<long> progress, CancellationToken cancellationToken = default);

    /// <summary>
    /// Moves a file.
    /// </summary>
    /// <param name="oldFileName">Existing name of the file</param>
    /// <param name="newFileName">New name of the file</param>
    /// <param name="overwrite">Whether an existing file with the new name shall be overwritten</param>
    void Move(string oldFileName, string newFileName, bool overwrite = true);

    /// <summary>
    /// Creates a file and opens a stream for writing.
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns>the stream to write in</returns>
    SIO.Stream Create(string fileName);

    /// <summary>
    /// Deletes a file.
    /// </summary>
    /// <param name="fileName">The file name</param>
    void Delete(string fileName);

    /// <summary>
    /// Sets attribute flags to a file.
    /// </summary>
    /// <param name="fileName">The file name</param>
    /// <param name="fileAttributes">File attribute flags</param>
    void SetAttributes(string fileName, SIO.FileAttributes fileAttributes);

    /// <summary>
    /// Creates or opens a file for writing UTF-8 encoded text. If the file already exists, its contents are overwritten.
    /// </summary>
    /// <param name="path">the file to be opened for writing</param>
    /// <returns>a <see cref="SIO.StreamWriter "/> that writes to the specified file using UTF-8 encoding</returns>
    SIO.StreamWriter CreateText(string path);

    /// <summary>
    /// Appends lines to a file, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    void AppendAllLines(string path, IEnumerable<string> contents);

    /// <summary>
    /// Appends lines to a file by using a specified encoding, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding);

    /// <summary>
    /// Opens a file, appends the specified string to the file, and then closes the file. If the file does not exist, this method creates a file, writes the specified string to the file, then closes the file.
    /// </summary>
    void AppendAllText(string path, string contents);

    /// <summary>
    /// Appends the specified string to the file using the specified encoding, creating the file if it does not already exist.
    /// </summary>
    void AppendAllText(string path, string contents, Encoding encoding);

    /// <summary>
    /// Creates a StreamWriter that appends UTF-8 encoded text to an existing file, or to a new file if the specified file does not exist.
    /// </summary>
    SIO.StreamWriter AppendText(string path);

    /// <summary>
    /// Gets the FileAttributes of the file on the path.
    /// </summary>
    SIO.FileAttributes GetAttributes(string path);

    /// <summary>
    /// Returns the creation date and time of the specified file or directory.
    /// </summary>
    DateTime GetCreationTime(string path);

    /// <summary>
    /// Returns the creation date and time, in coordinated universal time (UTC), of the specified file or directory.
    /// </summary>
    DateTime GetCreationTimeUtc(string path);

    /// <summary>
    /// Returns the date and time the specified file or directory was last accessed.
    /// </summary>
    DateTime GetLastAccessTime(string path);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last accessed.
    /// </summary>
    DateTime GetLastAccessTimeUtc(string path);

    /// <summary>
    /// Returns the date and time the specified file or directory was last written to.
    /// </summary>
    DateTime GetLastWriteTime(string path);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last written to.
    /// </summary>
    DateTime GetLastWriteTimeUtc(string path);

    /// <summary>
    /// Opens a FileStream on the specified path with read/write access with no sharing.
    /// </summary>
    SIO.Stream Open(string path, SIO.FileMode mode);

    /// <summary>
    /// Opens a FileStream on the specified path, with the specified mode and access with no sharing.
    /// </summary>
    SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access);

    /// <summary>
    /// Opens a FileStream on the specified path, having the specified mode with read, write, or read/write access and the specified sharing option.
    /// </summary>
    SIO.Stream Open(string path, SIO.FileMode mode, SIO.FileAccess access, SIO.FileShare share);

    /// <summary>
    /// Opens an existing file for reading.
    /// </summary>
    SIO.Stream OpenRead(string path);

    /// <summary>
    /// Opens an existing UTF-8 encoded text file for reading.
    /// </summary>
    SIO.StreamReader OpenText(string path);

    /// <summary>
    /// Opens an existing file or creates a new file for writing.
    /// </summary>
    SIO.Stream OpenWrite(string path);

    /// <summary>
    /// Opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    byte[] ReadAllBytes(string path);

    /// <summary>
    /// Opens a text file, reads all lines of the file, and then closes the file.
    /// </summary>
    string[] ReadAllLines(string path);

    /// <summary>
    /// Opens a file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    string[] ReadAllLines(string path, Encoding encoding);

    /// <summary>
    /// Opens a text file, reads all the text in the file, and then closes the file.
    /// </summary>
    string ReadAllText(string path);

    /// <summary>
    /// Opens a file, reads all text in the file with the specified encoding, and then closes the file.
    /// </summary>
    string ReadAllText(string path, Encoding encoding);

    /// <summary>
    /// Replaces the contents of a specified file with the contents of another file, deleting the original file, and creating a backup of the replaced file.
    /// </summary>
    void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName);

    /// <summary>
    /// Replaces the contents of a specified file with the contents of another file, deleting the original file, and creating a backup of the replaced file and optionally ignores merge errors.
    /// </summary>
    void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors);

    /// <summary>
    /// Sets the date and time the file was created.
    /// </summary>
    void SetCreationTime(string path, DateTime creationTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the file was created.
    /// </summary>
    void SetCreationTimeUtc(string path, DateTime creationTimeUtc);

    /// <summary>
    /// Sets the date and time the specified file was last accessed.
    /// </summary>
    void SetLastAccessTime(string path, DateTime lastAccessTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the specified file was last accessed.
    /// </summary>
    void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc);

    /// <summary>
    /// Sets the date and time that the specified file was last written to.
    /// </summary>
    void SetLastWriteTime(string path, DateTime lastWriteTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the specified file was last written to.
    /// </summary>
    void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc);

    /// <summary>
    /// Creates a new file, writes the specified byte array to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllBytes(string path, byte[] bytes);

    /// <summary>
    /// Creates a new file, writes a collection of strings to the file, and then closes the file.
    /// </summary>
    void WriteAllLines(string path, IEnumerable<string> contents);

    /// <summary>
    /// Creates a new file by using the specified encoding, writes a collection of strings to the file, and then closes the file.
    /// </summary>
    void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding);

    /// <summary>
    /// Creates a new file, writes the specified string array to the file, and then closes the file.
    /// </summary>
    void WriteAllLines(string path, string[] contents);

    /// <summary>
    /// Creates a new file, writes the specified string array to the file by using the specified encoding, and then closes the file.
    /// </summary>
    void WriteAllLines(string path, string[] contents, Encoding encoding);

    /// <summary>
    /// Creates a new file, writes the specified string to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllText(string path, string contents);

    /// <summary>
    /// Creates a new file, writes the specified string to the file using the specified encoding, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllText(string path, string contents, Encoding encoding);

    /// <summary>
    /// Creates or overwrites a file in the specified path, specifying a buffer size.
    /// </summary>
    SIO.Stream Create(string path, int bufferSize);

    /// <summary>
    /// Creates or overwrites a file in the specified path, specifying a buffer size and options that describe how to create or overwrite the file.
    /// </summary>
    SIO.Stream Create(string path, int bufferSize, SIO.FileOptions options);

    /// <summary>
    /// Encrypts a file so that only the account used to encrypt the file can decrypt it.
    /// </summary>
    void Encrypt(string path);

    /// <summary>
    /// Decrypts a file that was encrypted by the current account using the <see cref="Encrypt(string)"/> method.
    /// </summary>
    void Decrypt(string path);

    /// <summary>
    /// Reads the lines of a file.
    /// </summary>
    IEnumerable<string> ReadLines(string path);

    /// <summary>
    /// Read the lines of a file that has a specified encoding.
    /// </summary>
    IEnumerable<string> ReadLines(string path, Encoding encoding);

#if NET
    /// <summary>
    /// Appends the specified byte array to the end of the file at the given path. If the file doesn't exist, this method creates a new file.
    /// </summary>
    void AppendAllBytes(string path, byte[] bytes);

    /// <summary>
    /// Appends the specified byte span to the end of the file at the given path. If the file doesn't exist, this method creates a new file.
    /// </summary>
    void AppendAllBytes(string path, ReadOnlySpan<byte> bytes);

    /// <summary>
    /// Asynchronously appends the specified byte array to the end of the file at the given path. If the file doesn't exist, this method creates a new file.
    /// </summary>
    Task AppendAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously appends the specified bytes to the end of the file at the given path. If the file doesn't exist, this method creates a new file.
    /// </summary>
    Task AppendAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously appends lines to a file, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    Task AppendAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously appends lines to a file by using a specified encoding, and then closes the file. If the specified file does not exist, this method creates a file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    Task AppendAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Appends the specified characters to the file, creating the file if it does not already exist.
    /// </summary>
    void AppendAllText(string path, ReadOnlySpan<char> contents);

    /// <summary>
    /// Appends the specified characters to the file using the specified encoding, creating the file if it does not already exist.
    /// </summary>
    void AppendAllText(string path, ReadOnlySpan<char> contents, Encoding encoding);

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified string to the file, and then closes the file.
    /// </summary>
    Task AppendAllTextAsync(string path, string contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified string to the file using the specified encoding, and then closes the file.
    /// </summary>
    Task AppendAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified characters to the file, and then closes the file.
    /// </summary>
    Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a file or creates the file if it does not already exist, appends the specified characters to the file using the specified encoding, and then closes the file.
    /// </summary>
    Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a file symbolic link identified by <paramref name="path"/> that points to <paramref name="pathToTarget"/>.
    /// </summary>
    IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget);

    /// <summary>
    /// Gets the target of the specified file link.
    /// </summary>
    /// <param name="linkPath">The path of the file link</param>
    /// <param name="returnFinalTarget">true to follow links to the final target; false to return the immediate next link</param>
    /// <returns>An <see cref="IFileSystemInfo"/> instance if <paramref name="linkPath"/> exists, independently if the target exists or not; null if <paramref name="linkPath"/> is not a link</returns>
    IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget);

    /// <summary>
    /// Gets the <see cref="SIO.FileAttributes"/> of the file on the path.
    /// </summary>
    SIO.FileAttributes GetAttributes(SafeFileHandle fileHandle);

    /// <summary>
    /// Sets the specified <see cref="SIO.FileAttributes"/> of the file or folder on the specified file handle.
    /// </summary>
    void SetAttributes(SafeFileHandle fileHandle, SIO.FileAttributes fileAttributes);

    /// <summary>
    /// Returns the creation date and time of the specified file or directory.
    /// </summary>
    DateTime GetCreationTime(SafeFileHandle fileHandle);

    /// <summary>
    /// Returns the creation date and time, in coordinated universal time (UTC), of the specified file or directory.
    /// </summary>
    DateTime GetCreationTimeUtc(SafeFileHandle fileHandle);

    /// <summary>
    /// Returns the date and time the specified file or directory was last accessed.
    /// </summary>
    DateTime GetLastAccessTime(SafeFileHandle fileHandle);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last accessed.
    /// </summary>
    DateTime GetLastAccessTimeUtc(SafeFileHandle fileHandle);

    /// <summary>
    /// Returns the date and time the specified file or directory was last written to.
    /// </summary>
    DateTime GetLastWriteTime(SafeFileHandle fileHandle);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or directory was last written to.
    /// </summary>
    DateTime GetLastWriteTimeUtc(SafeFileHandle fileHandle);

    /// <summary>
    /// Sets the date and time the file was created.
    /// </summary>
    void SetCreationTime(SafeFileHandle fileHandle, DateTime creationTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the file was created.
    /// </summary>
    void SetCreationTimeUtc(SafeFileHandle fileHandle, DateTime creationTimeUtc);

    /// <summary>
    /// Sets the date and time the specified file was last accessed.
    /// </summary>
    void SetLastAccessTime(SafeFileHandle fileHandle, DateTime lastAccessTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the specified file was last accessed.
    /// </summary>
    void SetLastAccessTimeUtc(SafeFileHandle fileHandle, DateTime lastAccessTimeUtc);

    /// <summary>
    /// Sets the date and time that the specified file was last written to.
    /// </summary>
    void SetLastWriteTime(SafeFileHandle fileHandle, DateTime lastWriteTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the specified file was last written to.
    /// </summary>
    void SetLastWriteTimeUtc(SafeFileHandle fileHandle, DateTime lastWriteTimeUtc);

    /// <summary>
    /// Gets the <see cref="SIO.UnixFileMode"/> of the file on the path.
    /// </summary>
    SIO.UnixFileMode GetUnixFileMode(string path);

    /// <summary>
    /// Gets the <see cref="SIO.UnixFileMode"/> of the specified file handle.
    /// </summary>
    SIO.UnixFileMode GetUnixFileMode(SafeFileHandle fileHandle);

    /// <summary>
    /// Sets the specified <see cref="SIO.UnixFileMode"/> of the file on the specified path.
    /// </summary>
    void SetUnixFileMode(string path, SIO.UnixFileMode mode);

    /// <summary>
    /// Sets the specified <see cref="SIO.UnixFileMode"/> of the specified file handle.
    /// </summary>
    void SetUnixFileMode(SafeFileHandle fileHandle, SIO.UnixFileMode mode);

    /// <summary>
    /// Initializes a new instance of the FileStream class with the specified path, creation mode, read/write and sharing permission, the access other FileStreams can have to the same file, the buffer size, additional file options and the allocation size.
    /// </summary>
    SIO.Stream Open(string path, SIO.FileStreamOptions options);

    /// <summary>
    /// Initializes a new instance of the <see cref="SafeFileHandle"/> class with the specified path, creation mode, read/write and sharing permission, the access other SafeFileHandles can have to the same file, additional file options and the allocation size.
    /// </summary>
    SafeFileHandle OpenHandle(string path, SIO.FileMode mode = SIO.FileMode.Open, SIO.FileAccess access = SIO.FileAccess.Read, SIO.FileShare share = SIO.FileShare.Read, SIO.FileOptions options = SIO.FileOptions.None, long preallocationSize = 0);

    /// <summary>
    /// Asynchronously opens a binary file, reads the contents of the file into a byte array, and then closes the file.
    /// </summary>
    Task<byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a text file, reads all lines of the file, and then closes the file.
    /// </summary>
    Task<string[]> ReadAllLinesAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a text file, reads all lines of the file with the specified encoding, and then closes the file.
    /// </summary>
    Task<string[]> ReadAllLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a text file, reads all the text in the file, and then closes the file.
    /// </summary>
    Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously opens a text file, reads all text in the file with the specified encoding, and then closes the file.
    /// </summary>
    Task<string> ReadAllTextAsync(string path, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously reads the lines of a file.
    /// </summary>
    IAsyncEnumerable<string> ReadLinesAsync(string path, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously reads the lines of a file that has a specified encoding.
    /// </summary>
    IAsyncEnumerable<string> ReadLinesAsync(string path, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new file, writes the specified byte span to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllBytes(string path, ReadOnlySpan<byte> bytes);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified byte array to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified bytes to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllBytesAsync(string path, ReadOnlyMemory<byte> bytes, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified lines to the file, and then closes the file.
    /// </summary>
    Task WriteAllLinesAsync(string path, IEnumerable<string> contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, write the specified lines to the file by using the specified encoding, and then closes the file.
    /// </summary>
    Task WriteAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new file, writes the specified characters to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllText(string path, ReadOnlySpan<char> contents);

    /// <summary>
    /// Creates a new file, writes the specified characters to the file using the specified encoding, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    void WriteAllText(string path, ReadOnlySpan<char> contents, Encoding encoding);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified string to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified string to the file using the specified encoding, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllTextAsync(string path, string contents, Encoding encoding, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified characters to the file, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asynchronously creates a new file, writes the specified characters to the file using the specified encoding, and then closes the file. If the target file already exists, it is overwritten.
    /// </summary>
    Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding, CancellationToken cancellationToken = default);
#endif
}