#if SUPPORTED_OS_PLATFORM
using System.Runtime.Versioning;
#endif
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
#if SUPPORTED_OS_PLATFORM
    [SupportedOSPlatform("windows")]
#endif
    internal sealed class EncryptOperation : FileOperation, IExecutingOperation
    {
        public EncryptOperation(TxFile file, string path)
            : base(file, path)
        {
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            _file.TxFileSystem.FileSystem.File.Encrypt(_path);
            Journalize(this);
        }

        public override void Rollback()
        {
            new DecryptOperation(_file, _path).Execute();
            Delete();
        }
    }
}
