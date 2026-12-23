using System;
using System.IO;
using System.IO.Abstractions;

namespace EQXMedia.TxFileSystem
{
    /// <summary>
    ///   Transactional directory info exposes methods to aid in the creation of <see cref="System.IO.DirectoryInfo" /> 
    ///   objects. Which can be used to get information about directories.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="false"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxDirectoryInfo</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.DirectoryInfo" />. 
    ///     It can't be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public sealed class TxDirectoryInfo : IDirectoryInfoFactory
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxDirectoryInfo(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <summary>
        ///   Returns information about the directory at the specified path.
        /// </summary>
        /// <param name="directoryName">The path of the directory to get information from.</param>
        /// <returns>The information about the directory.</returns>
#pragma warning disable S1133
        [Obsolete("Use New(string) instead.")]
#pragma warning restore S1133
        public IDirectoryInfo FromDirectoryName(string directoryName)
        {
            return TxFileSystem.FileSystem.DirectoryInfo.New(directoryName);
        }

        /// <summary>
        ///   Initializes a new instance of a wrapper for <see cref="DirectoryInfo" /> on the specified path.
        /// </summary>
        /// <param name="path">The path of the directory.</param>
        /// <returns>The wrapped directory information.</returns>
        public IDirectoryInfo New(string path)
        {
            return TxFileSystem.FileSystem.DirectoryInfo.New(path);
        }

        /// <summary>
        ///   Wraps an existing <see cref="DirectoryInfo" /> instance.
        /// </summary>
        /// <param name="directoryInfo">The directory info to wrap.</param>
        /// <returns>The wrapped directory information, or <c>null</c> if <paramref name="directoryInfo" /> is <c>null</c>.</returns>
        public IDirectoryInfo Wrap(DirectoryInfo directoryInfo)
        {
            return TxFileSystem.FileSystem.DirectoryInfo.Wrap(directoryInfo);
        }
    }
}
