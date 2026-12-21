using System;
using System.Collections.Generic;

namespace DoenaSoft.AbstractionLayer.IOServices;

/// <summary>
/// Interface to seperate path concerns from an concrete implementation.
/// </summary>
public interface IPath : IIOServiceItem
{
    /// <summary>
    /// Combines multiple path segments to each other, ensuring that they are properly concatenated.
    /// </summary>
    /// <param name="parts">the path parts</param>
    /// <returns>The combined path</returns>
    string Combine(params string[] parts);

    /// <summary>
    /// Returns the path of the temp folder.
    /// </summary>
    /// <returns>The path of the temp folder</returns>
    string GetTempPath();

    /// <summary>
    /// Returns all characters not allowed in a file name.
    /// </summary>
    /// <returns>All characters not allowed in a file name</returns>
    IEnumerable<char> GetInvalidFileNameChars();

    /// <summary>
    /// Returns all characters not allowed in a path.
    /// </summary>
    /// <returns>All characters not allowed in a path</returns>
    IEnumerable<char> GetInvalidPathChars();

    /// <summary>
    /// Returns the absolute path for the specified path string.
    /// </summary>
    /// <param name="path">the file or directory for which to obtain absolute path information</param>
    /// <returns>the fully qualified location of path, such as "C:\MyFile.txt"</returns>
    string GetFullPath(string path);

    /// <summary>
    /// Creates a uniquely named, zero-byte temporary file on disk and returns the full path of that file.
    /// </summary>
    /// <returns>the full path of the temporary file</returns>
    string GetTempFileName();

    /// <summary>
    /// Returns the file name of the specified path string without the extension.
    /// </summary>
    /// <param name="path">the path of the file</param>
    /// <returns>the string returned by System.IO.Path.GetFileName(System.String), minus the last period (.) and all characters following it</returns>
    string GetFileNameWithoutExtension(string path);

    /// <summary>
    /// Returns the extension of the specified path string.
    /// </summary>
    /// <param name="path">the path string from which to get the extension</param>
    /// <returns>
    /// The extension of the specified path (including the period "."), or null, or <see cref="string.Empty"/>.
    /// If path is null, it  returns null.
    /// If path does not have extension information, it returns <see cref="string.Empty"/>.
    /// </returns>
    string GetExtension(string path);

    /// <summary>
    /// Returns the folder information for the specified path string.
    /// </summary>
    /// <param name="path">the path of a file or folder</param>
    /// <returns>folder information for path, or null if path denotes a root folder or is null</returns>
    string GetFolderName(string path);

    /// <summary>
    /// Returns the file name and extension of the specified path string.
    /// </summary>
    /// <param name="path">the path string from which to obtain the file name and extension</param>
    /// <returns>the characters after the last folder separator character in path</returns>
    string GetFileName(string path);

    /// <summary>
    /// Returns the root folder information of the specified path.
    /// </summary>
    /// <param name="path">the path from which to obtain root folder information</param>
    /// <returns>the root folder of path, such as "C:\", or null if path is null, or an empty string if path does not contain root folder information</returns>
    string GetPathRoot(string path);

    /// <summary>
    /// Determines whether a path includes a file name extension.
    /// </summary>
    /// <param name="path">the path to search for an extension</param>
    /// <returns>true if the characters that follow the last folder separator or volume separator in the path include a period (.) followed by one or more characters; otherwise, false</returns>
    bool HasExtension(string path);

    /// <summary>
    /// Gets whether the specified path string contains absolute or relative path information.
    /// </summary>
    /// <param name="path">the path to test</param>
    /// <returns>true if path contains an absolute path; otherwise, false</returns>
    bool IsPathRooted(string path);

    /// <summary>
    /// Changes the extension of a path string.
    /// </summary>
    /// <param name="path">the path information to modify. The path cannot contain any of the characters defined in GetInvalidPathChars()</param>
    /// <param name="extension">the new extension (with or without a leading period). Specify null to remove an existing extension from path</param>
    /// <returns>the modified path information</returns>
    string ChangeExtension(string path, string extension);

    /// <summary>
    /// Returns a random folder name or file name.
    /// </summary>
    /// <returns>a random folder name or file name</returns>
    string GetRandomFileName();

    /// <summary>
    /// Provides a platform-specific character used to separate folder levels in a path string that reflects a hierarchical file system organization.
    /// </summary>
    char FolderSeparatorChar { get; }

    /// <summary>
    /// Provides a platform-specific alternate character used to separate folder levels in a path string that reflects a hierarchical file system organization.
    /// </summary>
    char AltFolderSeparatorChar { get; }

    /// <summary>
    /// A platform-specific separator character used to separate path strings in environment variables.
    /// </summary>
    char PathSeparator { get; }

    /// <summary>
    /// Provides a platform-specific volume separator character.
    /// </summary>
    char VolumeSeparatorChar { get; }

#if NET
    /// <summary>
    /// Combines a span of strings into a path.
    /// </summary>
    /// <param name="parts">the path parts</param>
    string Combine(params ReadOnlySpan<string> parts);

    /// <summary>
    /// Concatenates a span of path segments into a single path.
    /// </summary>
    /// <param name="parts">the path parts</param>
    string Join(params ReadOnlySpan<string> parts);

    /// <summary>
    /// Concatenates an array of path segments into a single path.
    /// </summary>
    /// <param name="parts">the path parts</param>
    string Join(params string[] parts);

    /// <summary>
    /// Concatenates two path segments into a single path.
    /// </summary>
    string Join(string path1, string path2);

    /// <summary>
    /// Concatenates three path segments into a single path.
    /// </summary>
    string Join(string path1, string path2, string path3);

    /// <summary>
    /// Concatenates four path segments into a single path.
    /// </summary>
    string Join(string path1, string path2, string path3, string path4);

    /// <summary>
    /// Concatenates two path segments into a single path.
    /// </summary>
    string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2);

    /// <summary>
    /// Concatenates three path segments into a single path.
    /// </summary>
    string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3);

    /// <summary>
    /// Concatenates four path segments into a single path.
    /// </summary>
    string Join(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, ReadOnlySpan<char> path4);

    /// <summary>
    /// Tries to concatenate two path segments into a single path, returning a value that indicates whether the operation succeeded.
    /// </summary>
    bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, Span<char> destination, out int charsWritten);

    /// <summary>
    /// Tries to concatenate three path segments into a single path, returning a value that indicates whether the operation succeeded.
    /// </summary>
    bool TryJoin(ReadOnlySpan<char> path1, ReadOnlySpan<char> path2, ReadOnlySpan<char> path3, Span<char> destination, out int charsWritten);

    /// <summary>
    /// Returns a value that indicates whether the specified path ends in a folder separator.
    /// </summary>
    bool EndsInFolderSeparator(string path);

    /// <summary>
    /// Returns a value that indicates whether the specified path ends in a folder separator.
    /// </summary>
    bool EndsInFolderSeparator(ReadOnlySpan<char> path);

    /// <summary>
    /// Trims one trailing folder separator from the specified path, if one exists.
    /// </summary>
    string TrimEndingFolderSeparator(string path);

    /// <summary>
    /// Trims one trailing folder separator from the specified path, if one exists.
    /// </summary>
    ReadOnlySpan<char> TrimEndingFolderSeparator(ReadOnlySpan<char> path);

    /// <summary>
    /// Determines whether the specified file or folder exists.
    /// </summary>
    bool Exists(string path);

    /// <summary>
    /// Returns the absolute path for the specified path string, resolved against the given base path.
    /// </summary>
    string GetFullPath(string path, string basePath);

    /// <summary>
    /// Returns a relative path from one path to another.
    /// </summary>
    string GetRelativePath(string relativeTo, string path);

    /// <summary>
    /// Returns a value that indicates whether the specified file path is fixed to a specific drive or UNC path.
    /// </summary>
    bool IsPathFullyQualified(string path);

    /// <summary>
    /// Returns a value that indicates whether the specified file path is fixed to a specific drive or UNC path.
    /// </summary>
    bool IsPathFullyQualified(ReadOnlySpan<char> path);

    /// <summary>
    /// Returns the folder information for the specified path represented by a character span.
    /// </summary>
    ReadOnlySpan<char> GetFolderName(ReadOnlySpan<char> path);

    /// <summary>
    /// Returns the extension of a file path that is represented by a read-only character span.
    /// </summary>
    ReadOnlySpan<char> GetExtension(ReadOnlySpan<char> path);

    /// <summary>
    /// Returns the file name and extension of a file path that is represented by a read-only character span.
    /// </summary>
    ReadOnlySpan<char> GetFileName(ReadOnlySpan<char> path);

    /// <summary>
    /// Returns the file name of a file path that is represented by a read-only character span without the extension.
    /// </summary>
    ReadOnlySpan<char> GetFileNameWithoutExtension(ReadOnlySpan<char> path);

    /// <summary>
    /// Gets the root folder information from the path contained in the specified character span.
    /// </summary>
    ReadOnlySpan<char> GetPathRoot(ReadOnlySpan<char> path);

    /// <summary>
    /// Determines whether the path represented by the specified character span includes a file name extension.
    /// </summary>
    bool HasExtension(ReadOnlySpan<char> path);

    /// <summary>
    /// Returns a value that indicates whether the specified character span contains a rooted path.
    /// </summary>
    bool IsPathRooted(ReadOnlySpan<char> path);
#endif
}