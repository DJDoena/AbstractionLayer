using DoenaSoft.AbstractionLayer.IOServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DoenaSoft.AbstractionLayer.IO.Default.Tests.Mocks;
using SIO = System.IO;

namespace DoenaSoft.AbstractionLayer.IO.Default.Tests;

[TestClass]
public class DefaultIOServicesTests
{
    private IIOServices _ioServices;

    private string _root;

    [TestInitialize]
    public void TestInitialize()
    {
        _ioServices = new IOServices.IOServices();
        _root = SIO.Path.Combine(SIO.Path.GetTempPath(), "AL_" + Guid.NewGuid().ToString("N"));

        SIO.Directory.CreateDirectory(_root);
    }

    [TestCleanup]
    public void TestCleanup()
    {
        if (SIO.Directory.Exists(_root))
        {
            SIO.Directory.Delete(_root, true);
        }
    }

    [TestMethod]
    public void File_ReadLines_ReturnsAllLines()
    {
        var path = this.GetPath("a.txt");
        _ioServices.File.WriteAllLines(path, new[] { "one", "two" });

        var lines = _ioServices.File.ReadLines(path).ToList();

        CollectionAssert.AreEqual(new[] { "one", "two" }, lines);
    }

    [TestMethod]
    public async Task File_WriteAndReadAsync_RoundTrips()
    {
        var path = this.GetPath("b.txt");

        await _ioServices.File.WriteAllTextAsync(path, "hello");
        await _ioServices.File.AppendAllTextAsync(path, " world".AsMemory());

        Assert.AreEqual("hello world", await _ioServices.File.ReadAllTextAsync(path));
    }

    [TestMethod]
    public void File_ReadOnlySpanOverloads_RoundTrip()
    {
        var path = this.GetPath("c.bin");

        _ioServices.File.WriteAllBytes(path, new byte[] { 1, 2 }.AsSpan());
        _ioServices.File.AppendAllBytes(path, new byte[] { 3 });

        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, _ioServices.File.ReadAllBytes(path));
    }

    [TestMethod]
    public void File_CreateWithBufferSize_CreatesFile()
    {
        var path = this.GetPath("d.txt");

        using (_ioServices.File.Create(path, 1024))
        {
        }

        Assert.IsTrue(_ioServices.File.Exists(path));
    }

    [TestMethod]
    public void Folder_Enumerate_ReturnsFilesAndFolders()
    {
        _ioServices.Folder.CreateFolder(this.GetPath("sub"));
        _ioServices.File.WriteAllText(this.GetPath("x.txt"), "x");
        _ioServices.File.WriteAllText(this.GetPath("sub", "y.txt"), "y");

        Assert.AreEqual(1, _ioServices.Folder.EnumerateFolderNames(_root).Count());
        Assert.AreEqual(1, _ioServices.Folder.EnumerateFileNames(_root).Count());
        Assert.AreEqual(2, _ioServices.Folder.EnumerateFileNames(_root, "*", SIO.SearchOption.AllDirectories).Count());
        Assert.AreEqual(2, _ioServices.Folder.EnumerateFileSystemEntryNames(_root).Count());
        Assert.AreEqual(2, _ioServices.Folder.EnumerateFiles(_root, "*", new SIO.EnumerationOptions { RecurseSubdirectories = true }).Count());
        Assert.AreEqual(2, _ioServices.Folder.GetFileSystemEntryNames(_root).Count());
    }

    [TestMethod]
    public void Folder_Delete_NonRecursive_ThrowsWhenNotEmpty()
    {
        var sub = this.GetPath("sub");
        _ioServices.Folder.CreateFolder(sub);
        _ioServices.File.WriteAllText(this.GetPath("sub", "y.txt"), "y");

        Assert.ThrowsExactly<IOException>(() => _ioServices.Folder.Delete(sub, false));

        _ioServices.Folder.Delete(sub, true);

        Assert.IsFalse(_ioServices.Folder.Exists(sub));
    }

    [TestMethod]
    public void Folder_Times_CanBeSetAndRead()
    {
        var time = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);

        _ioServices.Folder.SetLastWriteTimeUtc(_root, time);

        Assert.AreEqual(time, _ioServices.Folder.GetLastWriteTimeUtc(_root));
    }

    [TestMethod]
    public void Folder_GetFolderRoot_MatchesPathRoot()
    {
        Assert.AreEqual(SIO.Path.GetPathRoot(_root), _ioServices.Folder.GetFolderRoot(_root));
    }

    [TestMethod]
    public void FolderInfo_FileSystemInfos_ContainBothKinds()
    {
        var folder = _ioServices.GetFolder(_root);
        folder.CreateSubfolder("sub");
        _ioServices.File.WriteAllText(this.GetPath("x.txt"), "x");

        var infos = folder.GetFileSystemInfos().ToList();

        Assert.AreEqual(1, infos.OfType<IFolderInfo>().Count());
        Assert.AreEqual(1, infos.OfType<IFileInfo>().Count());
        Assert.AreEqual(2, folder.EnumerateFileSystemInfos().Count());
        Assert.AreEqual(1, folder.EnumerateFolders().Count());
        Assert.AreEqual(1, folder.EnumerateFiles("*.txt", SIO.SearchOption.TopDirectoryOnly).Count());
    }

    [TestMethod]
    public void FileInfo_Replace_ReplacesDestinationAndCreatesBackup()
    {
        var source = this.GetPath("source.txt");
        var destination = this.GetPath("destination.txt");
        var backup = this.GetPath("backup.txt");
        _ioServices.File.WriteAllText(source, "new");
        _ioServices.File.WriteAllText(destination, "old");

        var result = _ioServices.GetFile(source).Replace(destination, backup);

        Assert.AreEqual(destination, result.FullName);
        Assert.AreEqual("new", _ioServices.File.ReadAllText(destination));
        Assert.AreEqual("old", _ioServices.File.ReadAllText(backup));
    }

    [TestMethod]
    public void FileInfo_MoveToWithOverwrite_OverwritesTarget()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "new");
        _ioServices.File.WriteAllText(target, "old");

        _ioServices.GetFile(source).MoveTo(target, true);

        Assert.AreEqual("new", _ioServices.File.ReadAllText(target));
    }

    [TestMethod]
    public void File_MoveWithOverwrite_ReplacesTargetAndRemovesSource()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "new");
        _ioServices.File.WriteAllText(target, "old");

        _ioServices.File.Move(source, target, true);

        Assert.AreEqual("new", _ioServices.File.ReadAllText(target));
        Assert.IsFalse(_ioServices.File.Exists(source));
    }

    [TestMethod]
    public void File_MoveWithoutOverwrite_ExistingTarget_ThrowsAndKeepsBothFiles()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "new");
        _ioServices.File.WriteAllText(target, "old");

        Assert.ThrowsExactly<IOException>(() => _ioServices.File.Move(source, target, false));

        Assert.AreEqual("old", _ioServices.File.ReadAllText(target));
        Assert.AreEqual("new", _ioServices.File.ReadAllText(source));
    }

    [TestMethod]
    public void File_MoveWithOverwrite_MissingSource_KeepsExistingTarget()
    {
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(target, "old");

        Assert.ThrowsExactly<FileNotFoundException>(() => _ioServices.File.Move(this.GetPath("missing.txt"), target, true));

        Assert.AreEqual("old", _ioServices.File.ReadAllText(target));
    }

    [TestMethod]
    public void File_CopyWithProgress_CopiesContentAndReportsCumulativeBytes()
    {
        var source = this.GetPath("source.bin");
        var target = this.GetPath("target.bin");
        var content = new byte[(2 * 1024 * 1024) + 123];
        new Random(42).NextBytes(content);
        _ioServices.File.WriteAllBytes(source, content);

        var reports = new List<long>();

        _ioServices.File.Copy(source, target, false, new SynchronousProgress<long>(reports.Add));

        CollectionAssert.AreEqual(content, _ioServices.File.ReadAllBytes(target));
        Assert.IsTrue(reports.Count >= 3, "Progress should be reported per chunk.");
        CollectionAssert.AreEqual(reports.OrderBy(value => value).ToList(), reports);
        Assert.AreEqual(content.Length, reports.Last());
        Assert.IsFalse(_ioServices.File.Exists(target + ".part"));
    }

    [TestMethod]
    public void File_CopyWithProgress_CopiesTimestampsAndReadOnlyFlag()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "x");
        var written = new DateTime(2020, 1, 2, 3, 4, 5, DateTimeKind.Utc);
        _ioServices.File.SetLastWriteTimeUtc(source, written);
        _ioServices.File.SetAttributes(source, SIO.FileAttributes.ReadOnly);

        try
        {
            _ioServices.File.Copy(source, target, false, null);

            Assert.AreEqual(written, _ioServices.File.GetLastWriteTimeUtc(target));
            Assert.IsTrue(_ioServices.File.GetAttributes(target).HasFlag(SIO.FileAttributes.ReadOnly));
        }
        finally
        {
            _ioServices.File.SetAttributes(source, SIO.FileAttributes.Normal);

            if (_ioServices.File.Exists(target))
            {
                _ioServices.File.SetAttributes(target, SIO.FileAttributes.Normal);
            }
        }
    }

    [TestMethod]
    public void File_CopyWithProgress_Cancelled_RemovesPartialFileAndKeepsExistingTarget()
    {
        var source = this.GetPath("source.bin");
        var target = this.GetPath("target.bin");
        _ioServices.File.WriteAllBytes(source, new byte[3 * 1024 * 1024]);
        _ioServices.File.WriteAllText(target, "old");

        using var cancellation = new CancellationTokenSource();

        var progress = new SynchronousProgress<long>(_ => cancellation.Cancel());

        Assert.ThrowsExactly<OperationCanceledException>(() => _ioServices.File.Copy(source, target, true, progress, cancellation.Token));

        Assert.AreEqual("old", _ioServices.File.ReadAllText(target));
        Assert.IsFalse(_ioServices.File.Exists(target + ".part"));
    }

    [TestMethod]
    public void File_CopyWithProgress_Cancelled_DoesNotCreateTarget()
    {
        var source = this.GetPath("source.bin");
        var target = this.GetPath("target.bin");
        _ioServices.File.WriteAllBytes(source, new byte[3 * 1024 * 1024]);

        using var cancellation = new CancellationTokenSource();

        var progress = new SynchronousProgress<long>(_ => cancellation.Cancel());

        Assert.ThrowsExactly<OperationCanceledException>(() => _ioServices.File.Copy(source, target, false, progress, cancellation.Token));

        Assert.IsFalse(_ioServices.File.Exists(target));
        Assert.IsFalse(_ioServices.File.Exists(target + ".part"));
    }

    [TestMethod]
    public void File_CopyWithProgress_ExistingTargetWithoutOverwrite_ThrowsAndKeepsTarget()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "new");
        _ioServices.File.WriteAllText(target, "old");

        Assert.ThrowsExactly<IOException>(() => _ioServices.File.Copy(source, target, false, null));

        Assert.AreEqual("old", _ioServices.File.ReadAllText(target));
        Assert.IsFalse(_ioServices.File.Exists(target + ".part"));
    }

    [TestMethod]
    public void File_CopyWithProgress_MissingSource_RemovesPartialFile()
    {
        var target = this.GetPath("target.txt");

        Assert.ThrowsExactly<FileNotFoundException>(() => _ioServices.File.Copy(this.GetPath("missing.txt"), target, true, null));

        Assert.IsFalse(_ioServices.File.Exists(target));
        Assert.IsFalse(_ioServices.File.Exists(target + ".part"));
    }

    [TestMethod]
    public void FileInfo_CopyToWithProgress_ReturnsInfoOfTheCopy()
    {
        var source = this.GetPath("source.txt");
        var target = this.GetPath("target.txt");
        _ioServices.File.WriteAllText(source, "content");

        var copy = _ioServices.GetFile(source).CopyTo(target, false, null);

        Assert.AreEqual(target, copy.FullName);
        Assert.AreEqual("content", _ioServices.File.ReadAllText(target));
    }

    [TestMethod]
    public void Path_NewMembers_BehaveLikeSystemIOPath()
    {
        var path = _ioServices.Path;

        Assert.AreEqual(SIO.Path.Join("a", "b"), path.Join("a", "b"));
        Assert.AreEqual(SIO.Path.DirectorySeparatorChar, path.FolderSeparatorChar);
        Assert.AreEqual(SIO.Path.GetRelativePath(_root, this.GetPath("x")), path.GetRelativePath(_root, this.GetPath("x")));
        Assert.IsTrue(path.IsPathFullyQualified(_root));
        Assert.IsTrue(path.Exists(_root));
        Assert.IsTrue(path.EndsInFolderSeparator(_root + SIO.Path.DirectorySeparatorChar));
    }

    [TestMethod]
    public void FileSystemWatcher_CanBeConfiguredAndDisposed()
    {
        using var watcher = _ioServices.GetFileSystemWatcher();

        watcher.FolderName = _root;
        watcher.Filter = "*.txt";
        watcher.NotifyFilter = SIO.NotifyFilters.FileName;

        Assert.AreEqual(_root, watcher.FolderName);
        Assert.AreEqual("*.txt", watcher.Filter);
        Assert.AreEqual(SIO.NotifyFilters.FileName, watcher.NotifyFilter);
    }

    private string GetPath(params string[] relative)
        => SIO.Path.Combine(new[] { _root }.Concat(relative).ToArray());
}
