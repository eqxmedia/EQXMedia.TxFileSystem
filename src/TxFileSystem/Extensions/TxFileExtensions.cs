using System;

namespace EQXMedia.TxFileSystem.Backups
{
    internal static class TxFileExtensions
    {
        public static string GetBackupPath(this TxFile txFile, string path, Guid tempFileUuid)
        {
            var parentFullName = txFile.TxFileSystem.FileSystem.DirectoryInfo.New(path).Parent.FullName;
            var separator = txFile.TxFileSystem.FileSystem.Path.DirectorySeparatorChar;
            var backupDirectory = parentFullName.EndsWith(separator.ToString(), StringComparison.Ordinal)
                ? parentFullName
                : parentFullName + separator;
            var backupFile = backupDirectory + "tempfile_" + tempFileUuid + "_"
                + txFile.TxFileSystem.FileSystem.FileInfo.New(path).Name;

            return backupFile;
        }
    }
}
