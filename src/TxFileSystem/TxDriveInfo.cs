using System;
using System.IO;
using System.IO.Abstractions;

namespace EQXMedia.TxFileSystem
{
    /// <summary>
    ///   Transactional drive info exposes methods to aid in the creation of <see cref="System.IO.DriveInfo" /> 
    ///   objects. Which can be used to get information about drives.
    /// </summary>
    /// <remarks>
    ///   <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@modifying="false"]/remarks/*' />
    ///   <note type="note">
    ///     <c>TxDriveInfo</c> is used underlying at <see cref="EQXMedia.TxFileSystem.TxFileSystem.DriveInfo" />. 
    ///     It can't be used without a <see cref="EQXMedia.TxFileSystem.TxFileSystem" /> instance.
    ///   </note>
    /// </remarks>
    [Serializable]
    public sealed class TxDriveInfo : IDriveInfoFactory
    {
        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@context="constructor" and @param="TxFileSystem"]/*' />
        internal TxDriveInfo(TxFileSystem txFileSystem)
        {
            TxFileSystem = txFileSystem;
        }

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="FileSystem"]/*' />
        public IFileSystem FileSystem => TxFileSystem;

        /// <include file="../../Documentation/XmlDoc/TxFileSystem.XmlDoc.Extensions.xml" path='TxFileSystem.BaseDocs/Extensions/Classes/Class[@property="TxFileSystem"]/*' />
        internal TxFileSystem TxFileSystem { get; set; }

        /// <summary>
        ///   Returns information about the drive with the specified name.
        /// </summary>
        /// <param name="driveName">The name of the drive to retrieve information from.</param>
        /// <returns>The information about the drive with the specified name.</returns>
        /// <seealso cref="System.IO.DriveInfo" alt="Resembles System.IO.Abstractions.IDriveInfo" target="_blank"/>
#pragma warning disable S1133
        [Obsolete("Use New(string) instead.")]
#pragma warning restore S1133
        public IDriveInfo FromDriveName(string driveName)
        {
            return TxFileSystem.FileSystem.DriveInfo.New(driveName);
        }

        /// <summary>
        ///   Returns information about the drives.
        /// </summary>
        /// <returns>The information about the drives.</returns>
        /// <seealso cref="System.IO.DriveInfo" alt="Resembles System.IO.Abstractions.IDriveInfo" target="_blank"/>
        public IDriveInfo[] GetDrives()
        {
            return TxFileSystem.FileSystem.DriveInfo.GetDrives();
        }

        /// <summary>
        ///   Initializes a new instance of a wrapper for <see cref="DriveInfo" /> on the specified drive name.
        /// </summary>
        /// <param name="driveName">The name of the drive.</param>
        /// <returns>The wrapped drive information.</returns>
        public IDriveInfo New(string driveName)
        {
            return TxFileSystem.FileSystem.DriveInfo.New(driveName);
        }

        /// <summary>
        ///   Wraps an existing <see cref="DriveInfo" /> instance.
        /// </summary>
        /// <param name="driveInfo">The drive info to wrap.</param>
        /// <returns>The wrapped drive information, or <c>null</c> if <paramref name="driveInfo" /> is <c>null</c>.</returns>
        public IDriveInfo Wrap(DriveInfo driveInfo)
        {
            return TxFileSystem.FileSystem.DriveInfo.Wrap(driveInfo);
        }
    }
}
