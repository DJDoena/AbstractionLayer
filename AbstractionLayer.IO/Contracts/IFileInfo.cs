using System;
using System;
using System.Threading;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate FileInfo concerns from an concrete implementation.
/// </summary>
public interface IFileInfo : IFileSystemInfo, IEquatable<IFileInfo>
{
    /// <summary>
    /// Returns the folder that contains the file.
    /// </summary>
    IFolderInfo Folder { get; }

    /// <summary>
    /// Returns the path without the file name.
    /// </summary>
    string FolderName { get; }

    /// <summary>
    /// Returns the file name without path and extension.
    /// </summary>
    string NameWithoutExtension { get; }

    /// <summary>
    /// Returns the size in bytes.
    /// </summary>
    long Length { get; }

    /// <summary>
    /// Gets a value indicating whether the file is read-only.
    /// </summary>
    bool IsReadOnly { get; set; }

    /// <summary>
    /// Moves a specified file to a new location, providing the option to specify a new file name.
    /// </summary>
    /// <param name="targetFileName">the path to move the file to, which can specify a different file name</param>
    void MoveTo(string targetFileName);

#if NET
    /// <summary>
    /// Moves a specified file to a new location, providing the options to specify a new file name and to overwrite the destination file if it already exists.
    /// </summary>
    /// <param name="targetFileName">the path to move the file to, which can specify a different file name</param>
    /// <param name="overwrite">true to overwrite the destination file if it already exists; false otherwise</param>
    void MoveTo(string targetFileName, bool overwrite);
#endif

    /// <summary>
    /// Copies an existing file to a new file, disallowing the overwriting of an existing file.
    /// </summary>
    /// <param name="destFileName">The name of the new file to copy to.</param>
    IFileInfo CopyTo(string destFileName);

    /// <summary>
    /// Copies an existing file to a new file, allowing the overwriting of an existing file.
    /// </summary>
    /// <param name="destFileName">The name of the new file to copy to.</param>
    /// <param name="overwrite">true to allow an existing file to be overwritten; otherwise, false.</param>
    IFileInfo CopyTo(string destFileName, bool overwrite);

    /// <summary>
    /// Copies an existing file to a new file in chunks, so that the copy can be observed and cancelled while it is running. See <see cref="IFile.Copy(string, string, bool, IProgress{long}, CancellationToken)"/>.
    /// </summary>
    /// <param name="destFileName">The name of the new file to copy to.</param>
    /// <param name="overwrite">true to allow an existing file to be overwritten; otherwise, false.</param>
    /// <param name="progress">Receives the number of bytes copied so far after every chunk; may be null</param>
    /// <param name="cancellationToken">Cancels the copy between two chunks</param>
    IFileInfo CopyTo(string destFileName, bool overwrite, IProgress<long> progress, CancellationToken cancellationToken = default);

    /// <summary>
    /// Replaces the contents of a specified file with the file described by the current object, deleting the original file, and creating a backup of the replaced file.
    /// </summary>
    /// <param name="destinationFileName">The name of a file to replace with the current file</param>
    /// <param name="destinationBackupFileName">The name of a file with which to create a backup of the file described by the destinationFileName parameter</param>
    /// <returns>An <see cref="IFileInfo"/> that encapsulates information about the file described by the destinationFileName parameter</returns>
    IFileInfo Replace(string destinationFileName, string destinationBackupFileName);

    /// <summary>
    /// Replaces the contents of a specified file with the file described by the current object, deleting the original file, and creating a backup of the replaced file. Also specifies whether to ignore merge errors.
    /// </summary>
    /// <param name="destinationFileName">The name of a file to replace with the current file</param>
    /// <param name="destinationBackupFileName">The name of a file with which to create a backup of the file described by the destinationFileName parameter</param>
    /// <param name="ignoreMetadataErrors">true to ignore merge errors (such as attributes and access control lists) from the replaced file to the replacement file; otherwise, false</param>
    /// <returns>An <see cref="IFileInfo"/> that encapsulates information about the file described by the destinationFileName parameter</returns>
    IFileInfo Replace(string destinationFileName, string destinationBackupFileName, bool ignoreMetadataErrors);

    /// <summary>
    /// Encrypts a file so that only the account used to encrypt the file can decrypt it.
    /// </summary>
    void Encrypt();

    /// <summary>
    /// Decrypts a file that was encrypted by the current account using the <see cref="Encrypt"/> method.
    /// </summary>
    void Decrypt();

    /// <summary>
    /// Creates a StreamWriter that writes a new text file.
    /// </summary>
    SIO.StreamWriter CreateText();

    /// <summary>
    /// Creates a StreamWriter that appends text to the file represented by this instance of the file.
    /// </summary>
    SIO.StreamWriter AppendText();

    /// <summary>
    /// Creates a write-only FileStream.
    /// </summary>
    SIO.Stream Create();

    /// <summary>
    /// Opens a file in the specified mode.
    /// </summary>
    SIO.Stream Open(SIO.FileMode mode);

    /// <summary>
    /// Opens a file in the specified mode with read, write, or read/write access.
    /// </summary>
    SIO.Stream Open(SIO.FileMode mode, SIO.FileAccess access);

    /// <summary>
    /// Opens a file in the specified mode with read, write, or read/write access and the specified sharing option.
    /// </summary>
    SIO.Stream Open(SIO.FileMode mode, SIO.FileAccess access, SIO.FileShare share);

#if NET
    /// <summary>
    /// Initializes a new instance of the FileStream class with the specified creation mode, read/write and sharing permission, the access other FileStreams can have to the same file, the buffer size, additional file options and the allocation size.
    /// </summary>
    SIO.Stream Open(SIO.FileStreamOptions options);
#endif

    /// <summary>
    /// Creates a read-only FileStream.
    /// </summary>
    SIO.Stream OpenRead();

    /// <summary>
    /// Creates a StreamReader with UTF8 encoding that reads from an existing text file.
    /// </summary>
    SIO.StreamReader OpenText();

    /// <summary>
    /// Creates a write-only FileStream.
    /// </summary>
    SIO.Stream OpenWrite();
}