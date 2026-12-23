using System.Runtime.InteropServices;
using Xunit;

namespace EQXMedia.TxFileSystem.Tests.Attributes
{
    public sealed class LinuxOnlyFactAttribute : FactAttribute
    {
        public LinuxOnlyFactAttribute()
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Skip = "Test requires Linux.";
            }
        }
    }
}
