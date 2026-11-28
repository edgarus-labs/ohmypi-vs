using Microsoft.Win32.SafeHandles;

namespace Omp.Core.Processes;

/// <summary>
/// Represents a safe wrapper for a job handle to ensure the underlying resource is correctly released.
/// </summary>
internal sealed class SafeJobHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    public SafeJobHandle()
        : base(true)
    {
    }

    protected override bool ReleaseHandle() => NativeMethods.CloseHandle(handle);
}
