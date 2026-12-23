using System.IO;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class SetAttributesOperation : FileOperation, IExecutingOperation
    {
        private readonly FileAttributes _fileAttributes;
        private FileAttributes _previousAttributes;

        public SetAttributesOperation(TxFile file, string path, FileAttributes fileAttributes)
            : base(file, path)
        {
            _fileAttributes = fileAttributes;
        }

        public override OperationType OperationType => OperationType.ModifyInfo;

        public void Execute()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _previousAttributes = _file.TxFileSystem.FileSystem.File.GetAttributes(_path);
            }

            _file.TxFileSystem.FileSystem.File.SetAttributes(_path, _fileAttributes);
            Journalize(this);
        }

        public override void Rollback()
        {
            if (_file.TxFileSystem.FileSystem.File.Exists(_path))
            {
                _file.TxFileSystem.FileSystem.File.SetAttributes(_path, _previousAttributes);
            }

            Delete();
        }
    }
}
