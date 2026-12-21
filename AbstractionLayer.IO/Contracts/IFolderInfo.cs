﻿using System;
using System.Collections.Generic;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate FolderInfo concerns from an concrete implementation.
/// </summary>
public interface IFolderInfo : IFileSystemInfo, IEquatable<IFolderInfo>
{
    /// <summary>
    /// Returns the parent folder.
    /// </summary>
    IFolderInfo Parent { get; }

    /// <summary>
    /// Returns the root folder.
    /// </summary>
    IFolderInfo Root { get; }

    /// <summary>
    /// Returns the drive.
    /// </summary>
    IDriveInfo Drive { get; }

    /// <summary>
    /// Creates the folder.
    /// </summary>
    void Create();

    /// <summary>
    /// Returns all files in the folder according to the search pattern and option.
    /// </summary>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All files in the folder according to the search pattern and option</returns>
    IEnumerable<IFileInfo> GetFiles(string searchPattern
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Returns all folders in the folder according to the search pattern and option.
    /// </summary>
    /// <param name="searchPattern">The search pattern</param>
    /// <param name="searchOption">The search option</param>
    /// <returns>All folders in the folder according to the search pattern and option</returns>
    IEnumerable<IFolderInfo> GetFolders(string searchPattern
        , SIO.SearchOption searchOption = SIO.SearchOption.TopDirectoryOnly);

    /// <summary>
    /// Deletes the folder, and, if specified, any subdirectories and files in the folder.
    /// </summary>
    /// <param name="recursive">true to delete this folder, its subfolders, and all files; otherwise, false.</param>
    void Delete(bool recursive);

    /// <summary>
    /// Moves the folder and its contents to a new path.
    /// </summary>
    /// <param name="destFolderName">The path to the new location.</param>
    void MoveTo(string destFolderName);

    /// <summary>
    /// Returns the subfolders of the current folder.
    /// </summary>
    IEnumerable<IFolderInfo> GetFolders();

    /// <summary>
    /// Returns the subfolders of the current folder matching the given search pattern.
    /// </summary>
    IEnumerable<IFolderInfo> GetFolders(string searchPattern);

    /// <summary>
    /// Returns an enumerable collection of file information in the current directory.
    /// </summary>
    IEnumerable<IFileInfo> GetFiles();

    /// <summary>
    /// Returns an enumerable collection of file information that matches a search pattern.
    /// </summary>
    IEnumerable<IFileInfo> GetFiles(string searchPattern);

    /// <summary>
    /// Creates a subfolder or subfolders on the specified path. The specified path can be relative to this instance of the <see cref="IFolderInfo"/>.
    /// </summary>
    /// <param name="path">The specified path. This cannot be a different disk volume or Universal Naming Convention (UNC) name.</param>
    /// <returns>The last folder specified in path</returns>
    IFolderInfo CreateSubfolder(string path);

    /// <summary>
    /// Returns an enumerable collection of folder information in the current folder.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders();

    /// <summary>
    /// Returns an enumerable collection of folder information that matches a specified search pattern.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders(string searchPattern);

    /// <summary>
    /// Returns an enumerable collection of folder information that matches a specified search pattern and search subfolder option.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders(string searchPattern, SIO.SearchOption searchOption);

    /// <summary>
    /// Returns an enumerable collection of file information in the current folder.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles();

    /// <summary>
    /// Returns an enumerable collection of file information that matches a search pattern.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles(string searchPattern);

    /// <summary>
    /// Returns an enumerable collection of file information that matches a specified search pattern and search subfolder option.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles(string searchPattern, SIO.SearchOption searchOption);

    /// <summary>
    /// Returns an enumerable collection of file system information in the current folder.
    /// </summary>
    IEnumerable<IFileSystemInfo> EnumerateFileSystemInfos();

    /// <summary>
    /// Returns an enumerable collection of file system information that matches a specified search pattern.
    /// </summary>
    IEnumerable<IFileSystemInfo> EnumerateFileSystemInfos(string searchPattern);

    /// <summary>
    /// Returns an enumerable collection of file system information that matches a specified search pattern and search subfolder option.
    /// </summary>
    IEnumerable<IFileSystemInfo> EnumerateFileSystemInfos(string searchPattern, SIO.SearchOption searchOption);

    /// <summary>
    /// Returns the file system information entries in the current folder.
    /// </summary>
    IEnumerable<IFileSystemInfo> GetFileSystemInfos();

    /// <summary>
    /// Returns the file system information entries that matches a specified search pattern.
    /// </summary>
    IEnumerable<IFileSystemInfo> GetFileSystemInfos(string searchPattern);

    /// <summary>
    /// Returns the file system information entries that matches a specified search pattern and search subfolder option.
    /// </summary>
    IEnumerable<IFileSystemInfo> GetFileSystemInfos(string searchPattern, SIO.SearchOption searchOption);

#if NET
    /// <summary>
    /// Returns the subfolders of the current folder that match the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFolderInfo> GetFolders(string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the files of the current folder that match the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileInfo> GetFiles(string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns the file system information entries that matches the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileSystemInfo> GetFileSystemInfos(string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of folder information that matches the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFolderInfo> EnumerateFolders(string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of file information that matches the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileInfo> EnumerateFiles(string searchPattern, SIO.EnumerationOptions enumerationOptions);

    /// <summary>
    /// Returns an enumerable collection of file system information that matches the given search pattern and enumeration options.
    /// </summary>
    IEnumerable<IFileSystemInfo> EnumerateFileSystemInfos(string searchPattern, SIO.EnumerationOptions enumerationOptions);
#endif
}