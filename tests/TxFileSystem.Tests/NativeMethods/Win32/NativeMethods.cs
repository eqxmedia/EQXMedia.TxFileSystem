using System;
using System.IO;
#if !NET5_0_OR_GREATER
using System.Runtime.ConstrainedExecution;
#endif
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

namespace EQXMedia.TxFileSystem.Tests.NativeMethods.Win32
{
    [SuppressUnmanagedCodeSecurity()]
    internal static class NativeMethods
    {
#pragma warning disable SYSLIB1054
        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        internal static extern IntPtr CreateFile(
            string lpFileName,
            [MarshalAs(UnmanagedType.U4)] FileAccess fileAccess,
            [MarshalAs(UnmanagedType.U4)] FileShare fileShare,
            IntPtr lpSecurityAttributes,
            [MarshalAs(UnmanagedType.U4)] FileMode creationDisposition,
            [MarshalAs(UnmanagedType.U4)] FileAttributes fileAttributes,
            IntPtr templateFileHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
#if !NET5_0_OR_GREATER
        [ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
#endif
        [SuppressUnmanagedCodeSecurity]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern int GetFinalPathNameByHandle(
            IntPtr handle,
            [In, Out] StringBuilder path,
            int bufLen,
            int flags);
#pragma warning restore SYSLIB1054

        internal static string GetFinalPathNameByHandle(IntPtr handle)
        {
            var pathBuilder = new StringBuilder(512);
            var result = GetFinalPathNameByHandle(handle, pathBuilder, pathBuilder.Capacity, 0);
            if (result != 0)
            {
                var path = pathBuilder.ToString();

                return path.Replace(@"\\?\", "");
            }

            return null;
        }
    }
}
