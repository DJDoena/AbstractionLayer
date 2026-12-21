using System;
using System.Collections.Generic;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate folder concerns from an concrete implementation.
/// </summary>
public interface IFolder : IIOServiceItem
{
    /// <summary>
    /// Returns the WorkingFolder.
    /// </summary>
    string WorkingFolderName { get; }

    /// <summary>
    /// Returns whether a folder exists.
    /// </summary>
    /// <param name="folder">The folder name</param>
    bool Exists(string folder);

    /// <summary>
    /// Returns the full path for a folder.
    /// </summary>
    /// <param name="folder">The folder name</param>
    string GetFullPath(string folder);

    /// <summary>
    /// Deletes a folder,
    /// </summary>
    /// <param name="folder">The folder name</param>
    void Delete(string folder);

    /// <summary>
    /// Creates a folder.
    /// </summary>
    /// <param name="folder">The folder name</param>
    IFolderInfo CreateFolder(string folder);

    /// <summary>
    /// Returns all folders in a folder according to the search pattern and option.
    /// </summary>
    /// <param name="folder">The folder name</param>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All folders in the folder according to the search pattern and option</returns>
    IEnumerable<string> GetFolderNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns all folders in a folder according to the search pattern and option.
    /// </summary>
    /// <param name="folder">The folder name</param>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All folders in the folder according to the search pattern and option</returns>
    IEnumerable<IFolderInfo> GetFolders(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns all files in a folder according to the search pattern and option.
    /// </summary>
    /// <param name="folder">The folder name</param>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All files in the folder according to the search pattern and option</returns>
    IEnumerable<string> GetFileNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns all files in a folder according to the search pattern and option.
    /// </summary>
    /// <param name="folder">The folder name</param>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All files in the folder according to the search pattern and option</returns>
    IEnumerable<IFileInfo> GetFiles(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Moves a folder and its contents to a new location.
    /// </summary>
    /// <param name="sourceFolderName">The path of the folder to move.</param>
    /// <param name="destFolderName">The path to the new location for sourceFolderName.</param>
    void Move(string sourceFolderName, string destFolderName);

    /// <summary>
    /// Returns the current folder of the application.
    /// </summary>
    string GetCurrentFolder();

    /// <summary>
    /// Sets the application's current working folder to the specified folder.
    /// </summary>
    /// <param name="path">The path to which the current working folder is set.</param>
    void SetCurrentFolder(string path);

    /// <summary>
    /// Returns the names of subfolders (including their paths) in the specified folder.
    /// </summary>
    IEnumerable<string> GetFolders(string path);

    /// <summary>
    /// Returns the names of files (including their paths) in the specified folder.
    /// </summary>
    IEnumerable<string> GetFiles(string path);

    /// <summary>
    /// Retrieves the parent folder of the specified path.
    /// </summary>
    IFolderInfo GetParent(string path);

    /// <summary>
    /// Deletes a folder and, if specified, any subfolders and files in the folder.
    /// </summary>
    /// <param name="folder">The folder name</param>
    /// <param name="recursive">true to delete the folder, its subfolders, and all files; otherwise, false</param>
    void Delete(string folder, bool recursive);

    /// <summary>
    /// Returns the volume information, root information, or both for the specified path.
    /// </summary>
    string GetFolderRoot(string path);

    /// <summary>
    /// Retrieves the names of the logical drives on this computer in the form "&lt;drive letter&gt;:\".
    /// </summary>
    IEnumerable<string> GetLogicalDrives();

    /// <summary>
    /// Returns the names of all folders, files, or both in the specified folder that match the search pattern and option.
    /// </summary>
    IEnumerable<string> GetFileSystemEntryNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns an enumerable collection of folder names that match the search pattern and option.
    /// </summary>
    IEnumerable<string> EnumerateFolderNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns an enumerable collection of folder information that match the search pattern and option.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns an enumerable collection of file names that match the search pattern and option.
    /// </summary>
    IEnumerable<string> EnumerateFileNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns an enumerable collection of file information that match the search pattern and option.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns an enumerable collection of folder names and file names that match the search pattern and option.
    /// </summary>
    IEnumerable<string> EnumerateFileSystemEntryNames(string folder
        , string searchPattern = "*.*"
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns the creation date and time of the specified file or folder.
    /// </summary>
    DateTime GetCreationTime(string path);

    /// <summary>
    /// Returns the creation date and time, in coordinated universal time (UTC), of the specified file or folder.
    /// </summary>
    DateTime GetCreationTimeUtc(string path);

    /// <summary>
    /// Returns the date and time the specified file or folder was last accessed.
    /// </summary>
    DateTime GetLastAccessTime(string path);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or folder was last accessed.
    /// </summary>
    DateTime GetLastAccessTimeUtc(string path);

    /// <summary>
    /// Returns the date and time the specified file or folder was last written to.
    /// </summary>
    DateTime GetLastWriteTime(string path);

    /// <summary>
    /// Returns the date and time, in coordinated universal time (UTC), that the specified file or folder was last written to.
    /// </summary>
    DateTime GetLastWriteTimeUtc(string path);

    /// <summary>
    /// Sets the creation date and time for the specified file or folder.
    /// </summary>
    void SetCreationTime(string path, DateTime creationTime);

    /// <summary>
    /// Sets the creation date and time, in coordinated universal time (UTC), for the specified file or folder.
    /// </summary>
    void SetCreationTimeUtc(string path, DateTime creationTimeUtc);

    /// <summary>
    /// Sets the date and time the specified file or folder was last accessed.
    /// </summary>
    void SetLastAccessTime(string path, DateTime lastAccessTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that the specified file or folder was last accessed.
    /// </summary>
    void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc);

    /// <summary>
    /// Sets the date and time a folder was last written to.
    /// </summary>
    void SetLastWriteTime(string path, DateTime lastWriteTime);

    /// <summary>
    /// Sets the date and time, in coordinated universal time (UTC), that a folder was last written to.
    /// </summary>
    void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc);

#if NET
    /// <summary>
    /// Creates all folders and subfolders in the specified path unless they already exist, and applies the specified Unix file mode to newly created folders.
    /// </summary>
    IFolderInfo CreateFolder(string folder, SIO.UnixFileMode unixCreateMode);

    /// <summary>
    /// Creates a folder symbolic link identified by <paramref name="path"/> that points to <paramref name="pathToTarget"/>.
    /// </summary>
    IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget);

    /// <summary>
    /// Creates a uniquely-named, empty folder in the current user's temporary folder.
    /// </summary>
    /// <param name="prefix">An optional string to start the folder name</param>
    IFolderInfo CreateTempSubfolder(string prefix = null);

    /// <summary>
    /// Gets the target of the specified folder link.
    /// </summary>
    /// <param name="linkPath">The path of the folder link</param>
    /// <param name="returnFinalTarget">true to follow links to the final target; false to return the immediate next link</param>
    /// <returns>An <see cref="IFileSystemInfo"/> instance if <paramref name="linkPath"/> exists, independently if the target exists or not; null if <paramref name="linkPath"/> is not a link</returns>
    IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget);

    /// <summary>
    /// Returns the names of folders that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> GetFolderNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the folders that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFolderInfo> GetFolders(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the names of files that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> GetFileNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the files that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileInfo> GetFiles(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the names of all folders and files that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> GetFileSystemEntryNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of folder names that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> EnumerateFolderNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of folder information that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of file names that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> EnumerateFileNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of file information that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of folder names and file names that match the search pattern and enumeration options.
    /// </summary>
    IEnumerable<string> EnumerateFileSystemEntryNames(string folder, string searchPattern, SIO.EnumerationOptions enumerationOptions);
#endif
}