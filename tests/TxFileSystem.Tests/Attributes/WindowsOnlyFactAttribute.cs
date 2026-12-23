using System.Runtime.InteropServices;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Attributes
{
    public sealed class WindowsOnlyFactAttribute : FactAttribute
    {
        public WindowsOnlyFactAttribute()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Skip = "Test requires Windows.";
            }
        }
    }
}
