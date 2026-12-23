using System;
using System.IO;
using System.IO.Abstractions;

namespace EQXMedia.TxFileSystem
{
    /// <summary>
    ///   Transactional file info exposes methods to aid in the creation of <see cref="System.IO.FileInfo" /> 
    ///   objects. Which can be used to get information about files.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="false"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxFileInfo</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.FileInfo" />. 
    ///     It can't be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public class TxFileInfo : IFileInfoFactory
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxFileInfo(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <summary>
        ///   Returns information about the file at the specified path.
        /// </summary>
        /// <param name="fileName">The path of the file to get information from.</param>
        /// <returns>The information about the file.</returns>
#pragma warning disable S1133
        [Obsolete("Use New(string) instead.")]
#pragma warning restore S1133
        public IFileInfo FromFileName(string fileName)
        {
            return TxFileSystem.FileSystem.FileInfo.New(fileName);
        }

        /// <summary>
        ///   Initializes a new instance of a wrapper for <see cref="FileInfo" /> on the specified path.
        /// </summary>
        /// <param name="fileName">The path of the file.</param>
        /// <returns>The wrapped file information.</returns>
        public IFileInfo New(string fileName)
        {
            return TxFileSystem.FileSystem.FileInfo.New(fileName);
        }

        /// <summary>
        ///   Wraps an existing <see cref="FileInfo" /> instance.
        /// </summary>
        /// <param name="fileInfo">The file info to wrap.</param>
        /// <returns>The wrapped file information, or <c>null</c> if <paramref name="fileInfo" /> is <c>null</c>.</returns>
        public IFileInfo Wrap(FileInfo fileInfo)
        {
            return TxFileSystem.FileSystem.FileInfo.Wrap(fileInfo);
        }
    }
}
