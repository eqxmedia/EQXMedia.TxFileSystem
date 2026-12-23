using System;
using System.IO;
using System.IO.Abstractions;

namespace EQXMedia.TxFileSystem
{
    /// <summary>
    ///   Transactional file system watcher exposes a factory to aid in the creation of <see 
    ///     cref="System.IO.FileSystemWatcher" /> objects. Which enables listening to file system change 
    ///   notifications and raise events when a directory, or file in a directory, changes.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="false"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxFileSystemWatcher</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.FileSystemWatcher" />. 
    ///     It can't be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public sealed class TxFileSystemWatcher : IFileSystemWatcherFactory
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxFileSystemWatcher(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <inheritdoc cref="System.IO.FileSystemWatcher()" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@type="TxFileSystemWatcher" and @method="CreateNew"]/*' />
#pragma warning disable S1133
        [Obsolete("Use New() instead.")]
#pragma warning restore S1133
        public IFileSystemWatcher CreateNew()
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New();
        }

        /// <inheritdoc cref="System.IO.FileSystemWatcher(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@type="TxFileSystemWatcher" and @method="CreateNew"]/*' />
#pragma warning disable S1133
        [Obsolete("Use New(string) instead.")]
#pragma warning restore S1133
        public IFileSystemWatcher CreateNew(string path)
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New(path);
        }

        /// <inheritdoc cref="System.IO.FileSystemWatcher(string, string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@type="TxFileSystemWatcher" and @method="CreateNew"]/*' />
#pragma warning disable S1133
        [Obsolete("Use New(string, string) instead.")]
#pragma warning restore S1133
        public IFileSystemWatcher CreateNew(string path, string filter)
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New(path, filter);
        }

        /// <inheritdoc cref="System.IO.FileSystemWatcher()" />
        public IFileSystemWatcher New()
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New();
        }

        /// <inheritdoc cref="System.IO.FileSystemWatcher(string)" />
        public IFileSystemWatcher New(string path)
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New(path);
        }

        /// <inheritdoc cref="System.IO.FileSystemWatcher(string, string)" />
        public IFileSystemWatcher New(string path, string filter)
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.New(path, filter);
        }

        /// <summary>
        ///   Wraps an existing <see cref="FileSystemWatcher" /> instance.
        /// </summary>
        /// <param name="fileSystemWatcher">The file system watcher to wrap.</param>
        /// <returns>The wrapped file system watcher, or <c>null</c> if <paramref name="fileSystemWatcher" /> is <c>null</c>.</returns>
        public IFileSystemWatcher Wrap(FileSystemWatcher fileSystemWatcher)
        {
            return TxFileSystem.FileSystem.FileSystemWatcher.Wrap(fileSystemWatcher);
        }
    }
}
