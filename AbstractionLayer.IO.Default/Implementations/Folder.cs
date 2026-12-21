using System;
using System.Collections.Generic;
using System.Linq;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

internal sealed class Folder : IOServiceItem, IFolder
{
    private readonly ILogger _logger;

    public Folder(IIOServices ioServices
        , ILogger logger)
        : base(ioServices)
    {
        _logger = logger;
    }

    public Folder(IIOServices ioServices)
        : this(ioServices, null)
    {
    }

    #region IFolder

    public string WorkingFolderName
        => Environment.CurrentDirectory;

    public bool Exists(string folder)
        => SIO.Directory.Exists(folder);

    public string GetFullPath(string folder)
        => SIO.Path.GetFullPath(folder);

    public void Delete(string folder)
    {
        _logger?.WriteLine($"Delete folder \"{folder}\"");

        SIO.Directory.Delete(folder, true);
    }

    public IFolderInfo CreateFolder(string folder)
    {
        _logger?.WriteLine($"Create folder \"{folder}\"");

        var actual = SIO.Directory.CreateDirectory(folder);

        return new FolderInfo(this.IOServices, actual);
    }

    public IEnumerable<string> GetFolderNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.GetDirectories(folder, searchPattern, searchOption)
            .OrderBy(item => item);

    public IEnumerable<IFolderInfo> GetFolders(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => this.GetFolderNames(folder, searchPattern, searchOption)
            .Select(f => new FolderInfo(this.IOServices, f));

    public IEnumerable<string> GetFileNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.GetFiles(folder, searchPattern, searchOption)
            .OrderBy(item => item);

    public IEnumerable<IFileInfo> GetFiles(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => this.GetFileNames(folder, searchPattern, searchOption)
            .Select(f => new FileInfo(this.IOServices, f));

    public void Move(string sourceFolderName, string destFolderName)
    {
        _logger?.WriteLine($"Move folder \"{sourceFolderName}\"", true);
        _logger?.WriteLine($"to          \"{destFolderName}\"");

        SIO.Directory.Move(sourceFolderName, destFolderName);
    }

    public string GetCurrentFolder()
        => SIO.Directory.GetCurrentDirectory();

    public void SetCurrentFolder(string path)
    {
        _logger?.WriteLine($"Set current folder to \"{path}\"");

        SIO.Directory.SetCurrentDirectory(path);
    }

    public IEnumerable<string> GetFolders(string path)
        => SIO.Directory.GetDirectories(path);

    public IEnumerable<string> GetFiles(string path)
        => SIO.Directory.GetFiles(path);

    public IFolderInfo GetParent(string path)
    {
        var parent = SIO.Directory.GetParent(path);

        return parent != null
            ? new FolderInfo(this.IOServices, parent)
            : null;
    }

    public void Delete(string folder, bool recursive)
    {
        _logger?.WriteLine($"Delete folder \"{folder}\"");

        SIO.Directory.Delete(folder, recursive);
    }

    public string GetFolderRoot(string path)
        => SIO.Directory.GetDirectoryRoot(path);

    public IEnumerable<string> GetLogicalDrives()
        => SIO.Directory.GetLogicalDrives();

    public IEnumerable<string> GetFileSystemEntryNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.GetFileSystemEntries(folder, searchPattern, searchOption)
            .OrderBy(item => item);

    public IEnumerable<string> EnumerateFolderNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.EnumerateDirectories(folder, searchPattern, searchOption);

    public IEnumerable<IFolderInfo> EnumerateFolders(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => this.EnumerateFolderNames(folder, searchPattern, searchOption)
            .Select(f => new FolderInfo(this.IOServices, f));

    public IEnumerable<string> EnumerateFileNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.EnumerateFiles(folder, searchPattern, searchOption);

    public IEnumerable<IFileInfo> EnumerateFiles(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => this.EnumerateFileNames(folder, searchPattern, searchOption)
            .Select(f => new FileInfo(this.IOServices, f));

    public IEnumerable<string> EnumerateFileSystemEntryNames(string folder
        , string searchPattern
        , SIO.SearchOption searchOption)
        => SIO.Directory.EnumerateFileSystemEntries(folder, searchPattern, searchOption);

    public DateTime GetCreationTime(string path)
        => SIO.Directory.GetCreationTime(path);

    public DateTime GetCreationTimeUtc(string path)
        => SIO.Directory.GetCreationTimeUtc(path);

    public DateTime GetLastAccessTime(string path)
        => SIO.Directory.GetLastAccessTime(path);

    public DateTime GetLastAccessTimeUtc(string path)
        => SIO.Directory.GetLastAccessTimeUtc(path);

    public DateTime GetLastWriteTime(string path)
        => SIO.Directory.GetLastWriteTime(path);

    public DateTime GetLastWriteTimeUtc(string path)
        => SIO.Directory.GetLastWriteTimeUtc(path);

    public void SetCreationTime(string path, DateTime creationTime)
        => SIO.Directory.SetCreationTime(path, creationTime);

    public void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
        => SIO.Directory.SetCreationTimeUtc(path, creationTimeUtc);

    public void SetLastAccessTime(string path, DateTime lastAccessTime)
        => SIO.Directory.SetLastAccessTime(path, lastAccessTime);

    public void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
        => SIO.Directory.SetLastAccessTimeUtc(path, lastAccessTimeUtc);

    public void SetLastWriteTime(string path, DateTime lastWriteTime)
        => SIO.Directory.SetLastWriteTime(path, lastWriteTime);

    public void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
        => SIO.Directory.SetLastWriteTimeUtc(path, lastWriteTimeUtc);

#if NET
    public IFolderInfo CreateFolder(string folder, SIO.UnixFileMode unixCreateMode)
    {
        _logger?.WriteLine($"Create folder \"{folder}\"");

        var actual = SIO.Directory.CreateDirectory(folder, unixCreateMode);

        return new FolderInfo(this.IOServices, actual);
    }

    public IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget)
    {
        _logger?.WriteLine($"Create symbolic link \"{path}\"", true);
        _logger?.WriteLine($"to                   \"{pathToTarget}\"");

        return FileSystemInfoFactory.Create(this.IOServices, SIO.Directory.CreateSymbolicLink(path, pathToTarget));
    }

    public IFolderInfo CreateTempSubfolder(string prefix = null)
    {
        var actual = SIO.Directory.CreateTempSubdirectory(prefix);

        _logger?.WriteLine($"Create temp folder \"{actual.FullName}\"");

        return new FolderInfo(this.IOServices, actual);
    }

    public IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget)
        => FileSystemInfoFactory.Create(this.IOServices, SIO.Directory.ResolveLinkTarget(linkPath, returnFinalTarget));

    public IEnumerable<string> GetFolderNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.GetDirectories(folder, searchPattern, enumerationOptions)
            .OrderBy(item => item);

    public IEnumerable<IFolderInfo> GetFolders(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => this.GetFolderNames(folder, searchPattern, enumerationOptions)
            .Select(f => new FolderInfo(this.IOServices, f));

    public IEnumerable<string> GetFileNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.GetFiles(folder, searchPattern, enumerationOptions)
            .OrderBy(item => item);

    public IEnumerable<IFileInfo> GetFiles(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => this.GetFileNames(folder, searchPattern, enumerationOptions)
            .Select(f => new FileInfo(this.IOServices, f));

    public IEnumerable<string> GetFileSystemEntryNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.GetFileSystemEntries(folder, searchPattern, enumerationOptions)
            .OrderBy(item => item);

    public IEnumerable<string> EnumerateFolderNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.EnumerateDirectories(folder, searchPattern, enumerationOptions);

    public IEnumerable<IFolderInfo> EnumerateFolders(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => this.EnumerateFolderNames(folder, searchPattern, enumerationOptions)
            .Select(f => new FolderInfo(this.IOServices, f));

    public IEnumerable<string> EnumerateFileNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.EnumerateFiles(folder, searchPattern, enumerationOptions);

    public IEnumerable<IFileInfo> EnumerateFiles(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => this.EnumerateFileNames(folder, searchPattern, enumerationOptions)
            .Select(f => new FileInfo(this.IOServices, f));

    public IEnumerable<string> EnumerateFileSystemEntryNames(string folder
        , string searchPattern
        , SIO.EnumerationOptions enumerationOptions)
        => SIO.Directory.EnumerateFileSystemEntries(folder, searchPattern, enumerationOptions);
#endif

    #endregion
}