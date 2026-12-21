#if !NET
using System.Runtime.InteropServices;

namespace DoenaSoft.AbstractionLayer.IOServices;

internal static class NativeMethods
{
    private const int MoveFileReplaceExisting = 0x1;

    private const int MoveFileCopyAllowed = 0x2;

    /// <summary>
    /// Does what <c>File.Move(source, target, true)</c> does on modern .NET: an existing target is replaced
    /// in a single operation, and a move across volumes falls back to copy and delete.
    /// </summary>
    public static void MoveReplacing(string sourceFileName
        , string targetFileName)
    {
        if (!MoveFileEx(sourceFileName, targetFileName, MoveFileReplaceExisting | MoveFileCopyAllowed))
        {
            Marshal.ThrowExceptionForHR(Marshal.GetHRForLastWin32Error());
        }
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool MoveFileEx(string existingFileName
        , string newFileName
        , int flags);
}
#endif
