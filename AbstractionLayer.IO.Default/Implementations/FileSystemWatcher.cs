using System.Diagnostics;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Standard implementation of <see cref="IFileSystemWatcher"/> for <see cref="SIO.FileSystemWatcher"/>.
/// </summary>
[DebuggerDisplay("Path={Actual.Path}, Filter={Actual.Filter}")]
internal sealed class FileSystemWatcher : IOServiceItem, IFileSystemWatcher
{
    private readonly SIO.FileSystemWatcher _actual;

    public FileSystemWatcher(IIOServices ioServices)
        : base(ioServices)
    {
        _actual = new SIO.FileSystemWatcher();
    }

    public FileSystemWatcher(IIOServices ioServices
        , string path
        , string filter)
        : base(ioServices)
    {
        _actual = new SIO.FileSystemWatcher(path, filter);
    }

    #region IFileSystemWatcher

    public string FolderName
    {
        get => _actual.Path;
        set => _actual.Path = value;
    }

    public string Filter
    {
        get => _actual.Filter;
        set => _actual.Filter = value;
    }

    public SIO.NotifyFilters NotifyFilter
    {
        get => _actual.NotifyFilter;
        set => _actual.NotifyFilter = value;
    }

    public int InternalBufferSize
    {
        get => _actual.InternalBufferSize;
        set => _actual.InternalBufferSize = value;
    }

    public System.ComponentModel.ISynchronizeInvoke SynchronizingObject
    {
        get => _actual.SynchronizingObject;
        set => _actual.SynchronizingObject = value;
    }

    public SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType)
        => _actual.WaitForChanged(changeType);

    public SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType, int timeout)
        => _actual.WaitForChanged(changeType, timeout);

#if NET
    public System.Collections.ObjectModel.Collection<string> Filters
        => _actual.Filters;

    public SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType, System.TimeSpan timeout)
        => _actual.WaitForChanged(changeType, timeout);
#endif

    public void Dispose()
        => _actual.Dispose();

    public event SIO.FileSystemEventHandler Changed
    {
        add => _actual.Changed += value;
        remove => _actual.Changed -= value;
    }

    public event SIO.ErrorEventHandler Error
    {
        add => _actual.Error += value;
        remove => _actual.Error -= value;
    }

    public bool IncludeSubFolders
    {
        get => _actual.IncludeSubdirectories;
        set => _actual.IncludeSubdirectories = value;
    }

    public bool EnableRaisingEvents
    {
        get => _actual.EnableRaisingEvents;
        set => _actual.EnableRaisingEvents = value;
    }

    public event SIO.FileSystemEventHandler Created
    {
        add => _actual.Created += value;
        remove => _actual.Created -= value;
    }

    public event SIO.RenamedEventHandler Renamed
    {
        add => _actual.Renamed += value;
        remove => _actual.Renamed -= value;
    }

    public event SIO.FileSystemEventHandler Deleted
    {
        add => _actual.Deleted += value;
        remove => _actual.Deleted -= value;
    }

    #endregion
}