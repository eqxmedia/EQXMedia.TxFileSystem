using System;
using System.IO.Abstractions;

#if ABSTRACTIONS_23
namespace EQXMedia.TxFileSystem
{
    /// <summary>
    ///   Transactional file version info exposes a factory to retrieve version information for files.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="false"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxFileVersionInfo</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.FileVersionInfo" />.
    ///     It can't be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public sealed class TxFileVersionInfo : IFileVersionInfoFactory
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxFileVersionInfo(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <inheritdoc cref="System.Diagnostics.FileVersionInfo.GetVersionInfo(string)" />
        public IFileVersionInfo GetVersionInfo(string fileName)
        {
            return TxFileSystem.FileSystem.FileVersionInfo.GetVersionInfo(fileName);
        }
    }
}
#endif
