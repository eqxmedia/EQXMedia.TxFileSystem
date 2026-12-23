using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Abstractions;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif
using System.Security.AccessControl;
using System.Text;
#if ASYNC_IO
using System.Threading;
using System.Threading.Tasks;
#endif
using global::EQXMedia.TxFileSystem.Operations.Files;
#if NET6_0_OR_GREATER
using Microsoft.Win32.SafeHandles;
#endif

namespace EQXMedia.TxFileSystem
{

    /// <summary>
    ///   Transactional file exposes methods for the creation, copying, deletion, moving, and opening of a single file,
    ///   aids in the creation of <see cref="System.IO.FileStream" /> objects and so on.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="true"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxFile</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.File" />. It can't 
    ///     be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public sealed class TxFile : IFile
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxFile(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <inheritdoc cref="System.IO.File.AppendAllLines(string, IEnumerable{string})"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllLines(string path, IEnumerable<string> contents)
        {
            new AppendAllLinesOperation(this, path, contents).Execute();
        }

        /// <inheritdoc cref="System.IO.File.AppendAllLines(string, IEnumerable{string}, Encoding)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllLines(string path, IEnumerable<string> contents, Encoding encoding)
        {
            new AppendAllLinesOperation(this, path, contents, encoding).Execute();
        }

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.AppendAllLinesAsync(string, IEnumerable{string}, CancellationToken)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllLinesAsync(string path, IEnumerable<string> contents,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllLinesOperation(this, path, contents).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.AppendAllLinesAsync(string, IEnumerable{string}, Encoding, CancellationToken)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllLinesOperation(this, path, contents, encoding).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.AppendAllText(string, string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllText(string path, string contents)
        {
            new AppendAllTextOperation(this, path, contents).Execute();
        }

        /// <inheritdoc cref="System.IO.File.AppendAllText(string, string, Encoding)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllText(string path, string contents, Encoding encoding)
        {
            new AppendAllTextOperation(this, path, contents, encoding).Execute();
        }

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.AppendAllText(string, ReadOnlySpan{char})" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllText(string path, ReadOnlySpan<char> contents)
        {
            new AppendAllTextOperation(this, path, new string(contents)).Execute();
        }

        /// <inheritdoc cref="System.IO.File.AppendAllText(string, ReadOnlySpan{char}, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllText(string path, ReadOnlySpan<char> contents, Encoding encoding)
        {
            new AppendAllTextOperation(this, path, new string(contents), encoding).Execute();
        }
#endif

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.AppendAllTextAsync(string, string?, CancellationToken)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllTextAsync(string path, string contents,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllTextOperation(this, path, contents).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.AppendAllTextAsync(string, string?, Encoding, CancellationToken)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllTextAsync(string path, string contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllTextOperation(this, path, contents, encoding).ExecuteAsync(cancellationToken);
        }
#endif

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.AppendAllTextAsync(string, ReadOnlyMemory{char}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllTextOperation(this, path, contents.ToString()).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.AppendAllTextAsync(string, ReadOnlyMemory{char}, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllTextOperation(this, path, contents.ToString(), encoding).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.AppendText(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public StreamWriter AppendText(string path)
        {
            return new AppendTextOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Copy(string, string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Copy(string sourceFileName, string destFileName)
        {
            new CopyOperation(this, sourceFileName, destFileName).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Copy(string, string, bool)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Copy(string sourceFileName, string destFileName, bool overwrite)
        {
            new CopyOperation(this, sourceFileName, destFileName, overwrite).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Create(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Create(string path)
        {
            return new CreateOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Create(string, int)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Create(string path, int bufferSize)
        {
            return new CreateOperation(this, path, bufferSize).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Create(string, int, FileOptions)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Create(string path, int bufferSize, FileOptions options)
        {
            return new CreateOperation(this, path, bufferSize, options).Execute();
        }

#if NET6_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.CreateSymbolicLink(string, string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="create"]/*' />
        public IFileSystemInfo CreateSymbolicLink(string path, string pathToTarget)
        {
            return new CreateSymbolicLinkOperation(this, path, pathToTarget).Execute();
        }
#endif

        /// <inheritdoc cref="System.IO.File.CreateText(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public StreamWriter CreateText(string path)
        {
            return new CreateTextOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Decrypt(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        public void Decrypt(string path)
        {
            new DecryptOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Delete(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Delete(string path)
        {
            new DeleteOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Encrypt(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        public void Encrypt(string path)
        {
            new EncryptOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Exists(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public bool Exists(string path)
        {
            return new ExistsOperation(this, path).Execute();
        }

        /// <summary>
        ///   Gets a <see cref="FileSecurity" /> object that encapsulates the access control list (ACL) entries for a specified file.
        /// </summary>
        /// <param name="path">The <c>path</c> to a file containing a FileSecurity object that describes the file's access control list (ACL) information.</param>
        /// <returns>A <see cref="FileSecurity" /> object that encapsulates the access control rules for the file described by the <c>path</c> parameter.</returns>
        /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
        /// <exception cref="System.Runtime.InteropServices.SEHException">The <c>path</c> parameter is <c>null</c>.</exception>
        /// <exception cref="SystemException">The file could not be found.</exception>
        /// <exception cref="UnauthorizedAccessException">
        ///   <para>The <c>path</c> parameter specified a file that is read-only.</para>
        ///   <para>-or-</para>
        ///   <para>This operation is not supported on the current platform.</para>
        ///   <para>-or-</para>
        ///   <para>The path parameter specified a directory.</para>
        ///   <para>-or-</para>
        ///   <para>The caller does not have the required permission.</para>
        /// </exception>
        /// <see href="https://docs.microsoft.com/en-us/dotnet/api/system.io.file.getaccesscontrol"
        ///   alt="File.GetAccessControl Method (System.IO) | Microsoft Docs" target="_blank" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        public FileSecurity GetAccessControl(string path)
        {
            return new GetAccessControlOperation(this, path).Execute();
        }

        /// <summary>
        ///   Gets a <see cref="FileSecurity" /> object that encapsulates the access control list (ACL) entries for a specified file.
        /// </summary>
        /// <param name="path">The <c>path</c> to a file containing a FileSecurity object that describes the file's access control list (ACL) information.</param>
        /// <param name="includeSections">One of the <see cref="AccessControlSections" /> values that specifies the type of access control list (ACL) information to receive.</param>
        /// <returns>A <see cref="FileSecurity" /> object that encapsulates the access control rules for the file described by the <c>path</c> parameter.</returns>
        /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
        /// <exception cref="System.Runtime.InteropServices.SEHException">The <c>path</c> parameter is <c>null</c>.</exception>
        /// <exception cref="SystemException">The file could not be found.</exception>
        /// <exception cref="UnauthorizedAccessException">
        ///   <para>The <c>path</c> parameter specified a file that is read-only.</para>
        ///   <para>-or-</para>
        ///   <para>This operation is not supported on the current platform.</para>
        ///   <para>-or-</para>
        ///   <para>The path parameter specified a directory.</para>
        ///   <para>-or-</para>
        ///   <para>The caller does not have the required permission.</para>
        /// </exception>
        /// <see href="https://docs.microsoft.com/en-us/dotnet/api/system.io.file.getaccesscontrol"
        ///   alt="File.GetAccessControl Method (System.IO) | Microsoft Docs" target="_blank" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        public FileSecurity GetAccessControl(string path, AccessControlSections includeSections)
        {
            return new GetAccessControlOperation(this, path, includeSections).Execute();
        }

        /// <inheritdoc cref="System.IO.File.GetAttributes(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public FileAttributes GetAttributes(string path)
        {
            return new GetAttributesOperation(this, path).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetAttributes(SafeFileHandle)" />
        public FileAttributes GetAttributes(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetAttributes(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetCreationTime(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetCreationTime(string path)
        {
            return new GetCreationTimeOperation(this, path).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetCreationTime(SafeFileHandle)" />
        public DateTime GetCreationTime(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetCreationTime(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetCreationTimeUtc(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetCreationTimeUtc(string path)
        {
            return new GetCreationTimeOperation(this, path, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetCreationTimeUtc(SafeFileHandle)" />
        public DateTime GetCreationTimeUtc(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetCreationTimeUtc(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetLastAccessTime(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetLastAccessTime(string path)
        {
            return new GetLastAccessTimeOperation(this, path).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetLastAccessTime(SafeFileHandle)" />
        public DateTime GetLastAccessTime(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetLastAccessTime(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetLastAccessTimeUtc(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetLastAccessTimeUtc(string path)
        {
            return new GetLastAccessTimeOperation(this, path, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetLastAccessTimeUtc(SafeFileHandle)" />
        public DateTime GetLastAccessTimeUtc(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetLastAccessTimeUtc(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetLastWriteTime(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetLastWriteTime(string path)
        {
            return new GetLastWriteTimeOperation(this, path).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetLastWriteTime(SafeFileHandle)" />
        public DateTime GetLastWriteTime(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetLastWriteTime(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.GetLastAccessTimeUtc(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public DateTime GetLastWriteTimeUtc(string path)
        {
            return new GetLastWriteTimeOperation(this, path, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetLastWriteTimeUtc(SafeFileHandle)" />
        public DateTime GetLastWriteTimeUtc(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetLastWriteTimeUtc(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.Move(string, string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Move(string sourceFileName, string destFileName)
        {
            new MoveOperation(this, sourceFileName, destFileName).Execute();
        }

#if NET5_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.Move(string, string, bool)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        /// <revisionHistory visible="true">
        ///   <revision date="04/08/2021" version="1.1.1" author="Jarno Kamminga" visible="true">
        ///     Fixed broken rollback functionality.
        ///   </revision>
        /// </revisionHistory>
        public void Move(string sourceFileName, string destFileName, bool overwrite)
        {
            new MoveOperation(this, sourceFileName, destFileName, overwrite).Execute();
        }
#endif

        /// <inheritdoc cref="System.IO.File.Open(string, FileMode)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Open(string path, FileMode mode)
        {
            return new OpenOperation(this, path, mode).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Open(string, FileMode, FileAccess)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Open(string path, FileMode mode, FileAccess access)
        {
            return new OpenOperation(this, path, mode, access).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Open(string, FileMode, FileAccess, FileShare)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Open(string path, FileMode mode, FileAccess access, FileShare share)
        {
            return new OpenOperation(this, path, mode, access, share).Execute();
        }

#if NET6_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.Open(string, FileStreamOptions)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream Open(string path, FileStreamOptions options)
        {
            return new OpenOperation(this, path, options).Execute();
        }

        /// <inheritdoc cref="System.IO.File.OpenHandle(string, FileMode, FileAccess, FileShare, FileOptions, long)" />
        public SafeFileHandle OpenHandle(string path, FileMode mode = FileMode.Open, FileAccess access = FileAccess.Read,
            FileShare share = FileShare.Read, FileOptions options = FileOptions.None, long preallocationSize = 0)
        {
            return TxFileSystem.FileSystem.File.OpenHandle(path, mode, access, share, options, preallocationSize);
        }
#endif

        /// <inheritdoc cref="System.IO.File.OpenRead(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public FileSystemStream OpenRead(string path)
        {
            return new OpenReadOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.OpenText(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public StreamReader OpenText(string path)
        {
            return new OpenTextOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.OpenWrite(string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public FileSystemStream OpenWrite(string path)
        {
            return new OpenWriteOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.ReadAllBytes(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public byte[] ReadAllBytes(string path)
        {
            return new ReadAllBytesOperation(this, path).Execute();
        }

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.ReadAllBytesAsync(string, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public Task<byte[]> ReadAllBytesAsync(string path, CancellationToken cancellationToken = default)
        {
            return new ReadAllBytesOperation(this, path).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.ReadAllLines(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public string[] ReadAllLines(string path)
        {
            return new ReadAllLinesOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.ReadAllLines(string, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public string[] ReadAllLines(string path, Encoding encoding)
        {
            return new ReadAllLinesOperation(this, path, encoding).Execute();
        }

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.ReadAllLinesAsync(string, CancellationToken)" />
        public Task<string[]> ReadAllLinesAsync(string path, CancellationToken cancellationToken = default)
        {
            return new ReadAllLinesOperation(this, path).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.ReadAllLinesAsync(string, Encoding, CancellationToken)" />
        public Task<string[]> ReadAllLinesAsync(string path, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new ReadAllLinesOperation(this, path, encoding).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.ReadAllText(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public string ReadAllText(string path)
        {
            return new ReadAllTextOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.ReadAllText(string, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public string ReadAllText(string path, Encoding encoding)
        {
            return new ReadAllTextOperation(this, path, encoding).Execute();
        }

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.ReadAllTextAsync(string, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public Task<string> ReadAllTextAsync(string path, CancellationToken cancellationToken = default)
        {
            return new ReadAllTextOperation(this, path).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.ReadAllTextAsync(string, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public Task<string> ReadAllTextAsync(string path, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new ReadAllTextOperation(this, path, encoding).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.ReadLines(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public IEnumerable<string> ReadLines(string path)
        {
            return new ReadLinesOperation(this, path).Execute();
        }

        /// <inheritdoc cref="System.IO.File.ReadLines(string, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public IEnumerable<string> ReadLines(string path, Encoding encoding)
        {
            return new ReadLinesOperation(this, path, encoding).Execute();
        }

        /// <inheritdoc cref="System.IO.File.Replace(string, string, string)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName)
        {
            new ReplaceOperation(this, sourceFileName, destinationFileName, destinationBackupFileName)
                .Execute();
        }

        /// <inheritdoc cref="System.IO.File.Replace(string, string, string, bool)"/>
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void Replace(string sourceFileName, string destinationFileName, string destinationBackupFileName,
            bool ignoreMetadataErrors)
        {
            new ReplaceOperation(this, sourceFileName, destinationFileName, destinationBackupFileName,
                ignoreMetadataErrors)
                .Execute();
        }

        /// <summary>
        ///   Applies access control list (ACL) entries described by a <see cref="FileSecurity" /> object to the specified file.
        /// </summary>
        /// <param name="path">A file to add or remove access control list (ACL) entries from.</param>
        /// <param name="fileSecurity">A <see cref="FileSecurity" /> object that describes an ACL entry to apply to the file described by the <c>path</c> parameter.</param>
        /// <exception cref="IOException">An I/O error occurred while opening the file.</exception>
        /// <exception cref="System.Runtime.InteropServices.SEHException">The <c>path</c> parameter is <c>null</c>.</exception>
        /// <exception cref="SystemException">The file could not be found.</exception>
        /// <exception cref="UnauthorizedAccessException">
        ///   <para>The <c>path</c> parameter specified a file that is read-only.</para>
        ///   <para>-or-</para>
        ///   <para>This operation is not supported on the current platform.</para>
        ///   <para>-or-</para>
        ///   <para>The path parameter specified a directory.</para>
        ///   <para>-or-</para>
        ///   <para>The caller does not have the required permission.</para>
        /// </exception>
        /// <exception cref="ArgumentNullException">The <c>fileSecurity</c> parameter is <c>null</c>.</exception>
        /// <see href="https://docs.microsoft.com/en-us/dotnet/api/system.io.file.setaccesscontrol"
        ///   alt="File.SetAccessControl(String, FileSecurity) Method (System.IO) | Microsoft Docs" target="_blank" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
#if SUPPORTED_OS_PLATFORM
        [SupportedOSPlatform("windows")]
#endif
        public void SetAccessControl(string path, FileSecurity fileSecurity)
        {
            new SetAccessControlOperation(this, path, fileSecurity).Execute();
        }

        /// <inheritdoc cref="System.IO.File.SetAttributes(string, FileAttributes)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetAttributes(string path, FileAttributes fileAttributes)
        {
            new SetAttributesOperation(this, path, fileAttributes).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetAttributes(SafeFileHandle, FileAttributes)" />
        public void SetAttributes(SafeFileHandle fileHandle, FileAttributes fileAttributes)
        {
            TxFileSystem.FileSystem.File.SetAttributes(fileHandle, fileAttributes);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetCreationTime(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetCreationTime(string path, DateTime creationTime)
        {
            new SetCreationTimeOperation(this, path, creationTime).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetCreationTime(SafeFileHandle, DateTime)" />
        public void SetCreationTime(SafeFileHandle fileHandle, DateTime creationTime)
        {
            TxFileSystem.FileSystem.File.SetCreationTime(fileHandle, creationTime);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetCreationTimeUtc(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetCreationTimeUtc(string path, DateTime creationTimeUtc)
        {
            new SetCreationTimeOperation(this, path, creationTimeUtc, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetCreationTimeUtc(SafeFileHandle, DateTime)" />
        public void SetCreationTimeUtc(SafeFileHandle fileHandle, DateTime creationTimeUtc)
        {
            TxFileSystem.FileSystem.File.SetCreationTimeUtc(fileHandle, creationTimeUtc);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetLastAccessTime(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetLastAccessTime(string path, DateTime lastAccessTime)
        {
            new SetLastAccessTimeOperation(this, path, lastAccessTime).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetLastAccessTime(SafeFileHandle, DateTime)" />
        public void SetLastAccessTime(SafeFileHandle fileHandle, DateTime lastAccessTime)
        {
            TxFileSystem.FileSystem.File.SetLastAccessTime(fileHandle, lastAccessTime);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetLastAccessTimeUtc(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetLastAccessTimeUtc(string path, DateTime lastAccessTimeUtc)
        {
            new SetLastAccessTimeOperation(this, path, lastAccessTimeUtc, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetLastAccessTimeUtc(SafeFileHandle, DateTime)" />
        public void SetLastAccessTimeUtc(SafeFileHandle fileHandle, DateTime lastAccessTimeUtc)
        {
            TxFileSystem.FileSystem.File.SetLastAccessTimeUtc(fileHandle, lastAccessTimeUtc);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetLastWriteTime(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetLastWriteTime(string path, DateTime lastWriteTime)
        {
            new SetLastWriteTimeOperation(this, path, lastWriteTime).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetLastWriteTime(SafeFileHandle, DateTime)" />
        public void SetLastWriteTime(SafeFileHandle fileHandle, DateTime lastWriteTime)
        {
            TxFileSystem.FileSystem.File.SetLastWriteTime(fileHandle, lastWriteTime);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetLastWriteTimeUtc(string, DateTime)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void SetLastWriteTimeUtc(string path, DateTime lastWriteTimeUtc)
        {
            new SetLastWriteTimeOperation(this, path, lastWriteTimeUtc, asUtc: true).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetLastWriteTimeUtc(SafeFileHandle, DateTime)" />
        public void SetLastWriteTimeUtc(SafeFileHandle fileHandle, DateTime lastWriteTimeUtc)
        {
            TxFileSystem.FileSystem.File.SetLastWriteTimeUtc(fileHandle, lastWriteTimeUtc);
        }
#endif

        /// <inheritdoc cref="System.IO.File.WriteAllBytes(string, byte[])" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllBytes(string path, byte[] bytes)
        {
            new WriteAllBytesOperation(this, path, bytes).Execute();
        }

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.WriteAllBytes(string, ReadOnlySpan{byte})" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllBytes(string path, ReadOnlySpan<byte> bytes)
        {
            new WriteAllBytesOperation(this, path, bytes.ToArray()).Execute();
        }
#endif

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.WriteAllBytesAsync(string, byte[], CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default)
        {
            return new WriteAllBytesOperation(this, path, bytes).ExecuteAsync(cancellationToken);
        }
#endif

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.WriteAllBytesAsync(string, ReadOnlyMemory{byte}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllBytesAsync(string path, ReadOnlyMemory<byte> bytes,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllBytesOperation(this, path, bytes.ToArray()).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.WriteAllLines(string, IEnumerable{string})" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllLines(string path, IEnumerable<string> contents)
        {
            new WriteAllLinesOperation(this, path, contents).Execute();
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLines(string, IEnumerable{string}, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllLines(string path, IEnumerable<string> contents, Encoding encoding)
        {
            new WriteAllLinesOperation(this, path, contents, encoding).Execute();
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLines(string, string[])" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllLines(string path, string[] contents)
        {
            new WriteAllLinesOperation(this, path, contents).Execute();
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLines(string, string[], Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllLines(string path, string[] contents, Encoding encoding)
        {
            new WriteAllLinesOperation(this, path, contents, encoding).Execute();
        }

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.WriteAllLinesAsync(string, IEnumerable{string}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllLinesAsync(string path, IEnumerable<string> contents,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllLinesOperation(this, path, contents).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLinesAsync(string, IEnumerable{string}, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllLinesAsync(string path, IEnumerable<string> contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllLinesOperation(this, path, contents, encoding).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLinesAsync(string, IEnumerable{string}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllLinesAsync(string path, string[] contents,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllLinesOperation(this, path, contents).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.WriteAllLinesAsync(string, IEnumerable{string}, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllLinesAsync(string path, string[] contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllLinesOperation(this, path, contents, encoding).ExecuteAsync(cancellationToken);
        }
#endif

        /// <inheritdoc cref="System.IO.File.WriteAllText(string, string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllText(string path, string contents)
        {
            new WriteAllTextOperation(this, path, contents).Execute();
        }
        /// <inheritdoc cref="System.IO.File.WriteAllText(string, string, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllText(string path, string contents, Encoding encoding)
        {
            new WriteAllTextOperation(this, path, contents, encoding).Execute();
        }

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.WriteAllText(string, ReadOnlySpan{char})" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllText(string path, ReadOnlySpan<char> contents)
        {
            new WriteAllTextOperation(this, path, new string(contents)).Execute();
        }

        /// <inheritdoc cref="System.IO.File.WriteAllText(string, ReadOnlySpan{char}, Encoding)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void WriteAllText(string path, ReadOnlySpan<char> contents, Encoding encoding)
        {
            new WriteAllTextOperation(this, path, new string(contents), encoding).Execute();
        }
#endif

#if ASYNC_IO
        /// <inheritdoc cref="System.IO.File.WriteAllTextAsync(string, string, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default)
        {
            return new WriteAllTextOperation(this, path, contents).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.WriteAllTextAsync(string, string, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllTextAsync(string path, string contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllTextOperation(this, path, contents, encoding).ExecuteAsync(cancellationToken);
        }
#endif

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.WriteAllTextAsync(string, ReadOnlyMemory{char}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllTextOperation(this, path, contents.ToString()).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.WriteAllTextAsync(string, ReadOnlyMemory{char}, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task WriteAllTextAsync(string path, ReadOnlyMemory<char> contents, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return new WriteAllTextOperation(this, path, contents.ToString(), encoding).ExecuteAsync(cancellationToken);
        }
#endif

#if NET6_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.ResolveLinkTarget(string, bool)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public IFileSystemInfo ResolveLinkTarget(string linkPath, bool returnFinalTarget)
        {
            return new ResolveLinkTargetOperation(this, linkPath, returnFinalTarget).Execute();
        }
#endif

#if NET7_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.ReadLinesAsync(string, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public IAsyncEnumerable<string> ReadLinesAsync(string path, CancellationToken cancellationToken = default)
        {
            return TxFileSystem.FileSystem.File.ReadLinesAsync(path, cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.ReadLinesAsync(string, Encoding, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        public IAsyncEnumerable<string> ReadLinesAsync(string path, Encoding encoding,
            CancellationToken cancellationToken = default)
        {
            return TxFileSystem.FileSystem.File.ReadLinesAsync(path, encoding, cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.GetUnixFileMode(string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="info"]/*' />
        [UnsupportedOSPlatform("windows")]
        public UnixFileMode GetUnixFileMode(string path)
        {
            return TxFileSystem.FileSystem.File.GetUnixFileMode(path);
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.GetUnixFileMode(SafeFileHandle)" />
        [UnsupportedOSPlatform("windows")]
        public UnixFileMode GetUnixFileMode(SafeFileHandle fileHandle)
        {
            return TxFileSystem.FileSystem.File.GetUnixFileMode(fileHandle);
        }
#endif

        /// <inheritdoc cref="System.IO.File.SetUnixFileMode(string, UnixFileMode)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        [UnsupportedOSPlatform("windows")]
        public void SetUnixFileMode(string path, UnixFileMode mode)
        {
            new SetUnixFileModeOperation(this, path, mode).Execute();
        }

#if NET8_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.SetUnixFileMode(SafeFileHandle, UnixFileMode)" />
        [UnsupportedOSPlatform("windows")]
        public void SetUnixFileMode(SafeFileHandle fileHandle, UnixFileMode mode)
        {
            TxFileSystem.FileSystem.File.SetUnixFileMode(fileHandle, mode);
        }
#endif
#endif

#if NET9_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.AppendAllBytes(string, byte[])" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllBytes(string path, byte[] bytes)
        {
            new AppendAllBytesOperation(this, path, bytes).Execute();
        }

        /// <inheritdoc cref="System.IO.File.AppendAllBytes(string, ReadOnlySpan{byte})" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public void AppendAllBytes(string path, ReadOnlySpan<byte> bytes)
        {
            new AppendAllBytesOperation(this, path, bytes.ToArray()).Execute();
        }

        /// <inheritdoc cref="System.IO.File.AppendAllBytesAsync(string, byte[], CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllBytesAsync(string path, byte[] bytes, CancellationToken cancellationToken = default)
        {
            return new AppendAllBytesOperation(this, path, bytes).ExecuteAsync(cancellationToken);
        }

        /// <inheritdoc cref="System.IO.File.AppendAllBytesAsync(string, ReadOnlyMemory{byte}, CancellationToken)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="modify"]/*' />
        public Task AppendAllBytesAsync(string path, ReadOnlyMemory<byte> bytes,
            CancellationToken cancellationToken = default)
        {
            return new AppendAllBytesOperation(this, path, bytes).ExecuteAsync(cancellationToken);
        }
#endif

#if NET11_0_OR_GREATER
        /// <inheritdoc cref="System.IO.File.CreateHardLink(string, string)" />
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Operations/Operation[@kind="FileOperation" and @type="create"]/*' />
        public IFileSystemInfo CreateHardLink(string path, string pathToTarget)
        {
            return new CreateHardLinkOperation(this, path, pathToTarget).Execute();
        }

        /// <inheritdoc cref="System.IO.File.OpenNullHandle()" />
        public SafeFileHandle OpenNullHandle()
        {
            return TxFileSystem.FileSystem.File.OpenNullHandle();
        }
#endif
    }
}
