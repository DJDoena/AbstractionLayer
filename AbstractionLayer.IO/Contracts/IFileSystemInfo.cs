using System;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate FileSystemInfo concerns from an concrete implementation.
/// Is the common base of <see cref="IFileInfo"/> and <see cref="IFolderInfo"/>.
/// </summary>
public interface IFileSystemInfo : IIOServiceItem
{
    /// <summary>
    /// Returns the name including the extension but without the path.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// Returns the extension including the leading '.'.
    /// </summary>
    string Extension { get; }

    /// <summary>
    /// Returns the full name including path.
    /// </summary>
    string FullName { get; }

    /// <summary>
    /// Returns whether the file or folder exists.
    /// </summary>
    bool Exists { get; }

    /// <summary>
    /// Gets or sets the attributes for the current file or folder.
    /// </summary>
    SIO.FileAttributes Attributes { get; set; }

    /// <summary>
    /// Gets or sets the time when the current file or folder was last written to.
    /// </summary>
    DateTime LastWriteTime { get; set; }

    /// <summary>
    /// Gets or sets the time (UTC) when the current file or folder was last written to.
    /// </summary>
    DateTime LastWriteTimeUtc { get; set; }

    /// <summary>
    /// Gets or sets the creation time of the current file or folder.
    /// </summary>
    DateTime CreationTime { get; set; }

    /// <summary>
    /// Gets or sets the creation time (UTC) of the current file or folder.
    /// </summary>
    DateTime CreationTimeUtc { get; set; }

    /// <summary>
    /// Gets or sets the time the current file or folder was last accessed.
    /// </summary>
    DateTime LastAccessTime { get; set; }

    /// <summary>
    /// Gets or sets the time (UTC) the current file or folder was last accessed.
    /// </summary>
    DateTime LastAccessTimeUtc { get; set; }

    /// <summary>
    /// Deletes the file or the folder (if it is empty).
    /// </summary>
    void Delete();

    /// <summary>
    /// Refreshes the state of the object.
    /// </summary>
    void Refresh();

#if NET
    /// <summary>
    /// Gets the target path of the link located in <see cref="FullName"/>, or null if this instance doesn't represent a link.
    /// </summary>
    string LinkTarget { get; }

    /// <summary>
    /// Gets or sets the Unix file mode for the current file or folder.
    /// </summary>
    SIO.UnixFileMode UnixFileMode { get; set; }

    /// <summary>
    /// Creates a symbolic link located in <see cref="FullName"/> that points to the specified path.
    /// </summary>
    /// <param name="pathToTarget">The path of the symbolic link target</param>
    void CreateAsSymbolicLink(string pathToTarget);

    /// <summary>
    /// Gets the target of the specified link.
    /// </summary>
    /// <param name="returnFinalTarget">true to follow links to the final target; false to return the immediate next link</param>
    /// <returns>An <see cref="IFileSystemInfo"/> instance if the link exists, independently if the target exists or not; null if this file or directory is not a link</returns>
    IFileSystemInfo ResolveLinkTarget(bool returnFinalTarget);
#endif
}
