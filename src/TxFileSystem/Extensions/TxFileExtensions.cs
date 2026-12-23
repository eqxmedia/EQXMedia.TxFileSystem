using System;

namespace EQXMedia.TxFileSystem.Backups
{
    internal static class TxFileExtensions
    {
        public static string GetBackupPath(this TxFile txFile, string path, Guid tempFileUuid)
        {
            var backupDirectory = txFile.TxFileSystem.FileSystem.DirectoryInfo.New(path).Parent.FullName
                + txFile.TxFileSystem.FileSystem.Path.DirectorySeparatorChar;
            var backupFile = backupDirectory + "tempfile_" + tempFileUuid + "_"
                + txFile.TxFileSystem.FileSystem.FileInfo.New(path).Name;

            return backupFile;
        }
    }
}
