using System;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate FileSystemWatcher concerns from an concrete implementation.
/// </summary>
public interface IFileSystemWatcher : IIOServiceItem, IDisposable
{
    /// <summary>
    /// Gets or sets the path of the folder to watch.
    /// </summary>
    string FolderName { get; set; }

    /// <summary>
    /// Gets or sets the filter string used to determine what files are monitored in a folder.
    /// </summary>
    string Filter { get; set; }

    /// <summary>
    /// Gets or sets the type of changes to watch for.
    /// </summary>
    SIO.NotifyFilters NotifyFilter { get; set; }

    /// <summary>
    /// Gets or sets the size (in bytes) of the internal buffer.
    /// </summary>
    int InternalBufferSize { get; set; }

    /// <summary>
    /// Gets or sets the object used to marshal the event handler calls issued as a result of a folder change.
    /// </summary>
    System.ComponentModel.ISynchronizeInvoke SynchronizingObject { get; set; }

    /// <summary>
    /// A synchronous method that returns a structure that contains specific information on the change that occurred, given the type of change you want to monitor.
    /// </summary>
    SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType);

    /// <summary>
    /// A synchronous method that returns a structure that contains specific information on the change that occurred, given the type of change you want to monitor and the time (in milliseconds) to wait before timing out.
    /// </summary>
    SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType, int timeout);

#if NET
    /// <summary>
    /// Gets the collection of all the filters used to determine what files are monitored in a folder.
    /// </summary>
    System.Collections.ObjectModel.Collection<string> Filters { get; }

    /// <summary>
    /// A synchronous method that returns a structure that contains specific information on the change that occurred, given the type of change you want to monitor and the time to wait before timing out.
    /// </summary>
    SIO.WaitForChangedResult WaitForChanged(SIO.WatcherChangeTypes changeType, TimeSpan timeout);
#endif

    /// <summary>
    /// Is raised when a file or folder is changed.
    /// </summary>
    event SIO.FileSystemEventHandler Changed;

    /// <summary>
    /// Is raised when the internal buffer overflows or another error occurs.
    /// </summary>
    event SIO.ErrorEventHandler Error;
    /// <summary>
    /// Starts/Ends the observation of the file system.
    /// </summary>
    bool EnableRaisingEvents { get; set; }

    /// <summary>
    /// Determines whether sub folders are included in the observation.
    /// </summary>
    bool IncludeSubFolders { get; set; }

    /// <summary>
    /// Is raised when a file is created.
    /// </summary>
    event SIO.FileSystemEventHandler Created;

    /// <summary>
    /// Is raised when a file is deleted.
    /// </summary>
    event SIO.FileSystemEventHandler Deleted;

    /// <summary>
    /// Is raised when a file is renamed.
    /// </summary>
    event SIO.RenamedEventHandler Renamed;
}