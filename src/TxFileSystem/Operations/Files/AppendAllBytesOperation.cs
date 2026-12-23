using global::EQXMedia.TxFileSystem.Abstractions;
using System;
using System.Threading;
using System.Threading.Tasks;

#if NET9_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Files
{
    internal sealed class AppendAllBytesOperation : FileOperation, IExecutingOperation, IAsyncOperation
    {
        private readonly byte[] _bytes;
        private readonly ReadOnlyMemory<byte>? _memoryBytes;

        public AppendAllBytesOperation(TxFile file, string path, byte[] bytes)
            : base(file, path)
        {
            _bytes = bytes;
        }

        public AppendAllBytesOperation(TxFile file, string path, ReadOnlyMemory<byte> bytes)
            : base(file, path)
        {
            _memoryBytes = bytes;
        }

        public override OperationType OperationType => OperationType.Modify;

        public void Execute()
        {
            Journalize(this);

            _file.TxFileSystem.FileSystem.File.AppendAllBytes(_path, _bytes);
        }

        public Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Journalize(this);

            if (_memoryBytes.HasValue)
            {
                return _file.TxFileSystem.FileSystem.File.AppendAllBytesAsync(_path, _memoryBytes.Value,
                    cancellationToken);
            }

            return _file.TxFileSystem.FileSystem.File.AppendAllBytesAsync(_path, _bytes, cancellationToken);
        }
    }
}
#endif
