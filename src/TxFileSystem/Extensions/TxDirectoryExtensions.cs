using System.IO;
using global::EQXMedia.TxFileSystem.Backups;

namespace EQXMedia.TxFileSystem.IO.Extensions
{
    internal static class TxDirectoryExtensions
    {
        public static void Copy(this TxDirectory @this, string sourceDirPath, string destDirPath,
            bool preserveProperties = true)
        {
            var fileSystem = @this.TxFileSystem.FileSystem;
            var fullSourceDirPath = fileSystem.Path.GetFullPath(sourceDirPath);
            var fullDestDirPath = fileSystem.Path.GetFullPath(destDirPath);

            fileSystem.Directory.CreateDirectory(fullDestDirPath);
            DirectoryMetadataSnapshot.ClearRestrictiveAttributes(fileSystem, fullDestDirPath);

            foreach (string dirPath in fileSystem.Directory.GetDirectories(fullSourceDirPath, "*",
                SearchOption.TopDirectoryOnly))
            {
                var subDirName = fileSystem.Path.GetFileName(dirPath);
                @this.Copy(dirPath, fileSystem.Path.Combine(fullDestDirPath, subDirName), preserveProperties);
            }

            foreach (string filePath in fileSystem.Directory.GetFiles(fullSourceDirPath, "*",
                SearchOption.TopDirectoryOnly))
            {
                var fileName = fileSystem.Path.GetFileName(filePath);
                var destFilePath = fileSystem.Path.Combine(fullDestDirPath, fileName);

                var fileSnapshot = preserveProperties
                    ? FileMetadataSnapshot.Capture(fileSystem, filePath)
                    : null;

                FileMetadataSnapshot.ClearRestrictiveAttributes(fileSystem, destFilePath);
                fileSystem.File.Copy(filePath, destFilePath, overwrite: true);

                if (preserveProperties)
                {
                    fileSnapshot?.Apply(fileSystem, destFilePath);
                }
                else
                {
                    FileMetadataSnapshot.ClearRestrictiveAttributes(fileSystem, destFilePath);
                }
            }

            if (preserveProperties)
            {
                var dirSnapshot = DirectoryMetadataSnapshot.Capture(fileSystem, fullSourceDirPath);
                dirSnapshot?.Apply(fileSystem, fullDestDirPath);
            }
        }

        public static void CopyRecursive(this TxDirectory @this, string sourceDirPath, string destDirPath,
            bool preserveProperties = true)
        {
            @this.Copy(sourceDirPath, destDirPath, preserveProperties);
        }
    }
}
