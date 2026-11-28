using Microsoft.Win32.SafeHandles;

namespace Omp.Core.Processes;

/// <summary>
/// Provides a safe wrapper for a system snapshot handle to ensure reliable resource cleanup and prevent handle leaks.
/// </summary>
internal sealed class SafeSnapshotHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    public SafeSnapshotHandle()
        : base(true)
    {
    }

    protected override bool ReleaseHandle() => NativeMethods.CloseHandle(handle);
}
