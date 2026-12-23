using System.Text;
using global::EQXMedia.TxFileSystem.Abstractions;

namespace EQXMedia.TxFileSystem.Operations.Files
{
#if ASYNC_IO
    using System.Threading;
    using System.Threading.Tasks;
#endif

    internal sealed class AppendAllTextOperation : FileOperation, IExecutingOperation
#if ASYNC_IO
        , IAsyncOperation
#endif
    {
        private readonly string _contents = null;
        private readonly Encoding _encoding = null;

        public AppendAllTextOperation(TxFile file, string path, string contents)
            : base(file, path)
        {
            _contents = contents;
        }

        public AppendAllTextOperation(TxFile file, string path, string contents, Encoding encoding)
            : this(file, path, contents)
        {
            _encoding = encoding;
        }

        public override OperationType OperationType => OperationType.Modify;

        public void Execute()
        {
            Journalize(this);

            if (_encoding == null)
            {
                _file.TxFileSystem.FileSystem.File.AppendAllText(_path, _contents);
            }
            else
            {
                _file.TxFileSystem.FileSystem.File.AppendAllText(_path, _contents, _encoding);
            }
        }

#if ASYNC_IO
        public Task ExecuteAsync(CancellationToken cancellationToken = default)
        {
            Journalize(this);

            if (_encoding == null)
            {
                return _file.TxFileSystem.FileSystem.File.AppendAllTextAsync(_path, _contents, cancellationToken);
            }
            else
            {
                return _file.TxFileSystem.FileSystem.File.AppendAllTextAsync(_path, _contents, _encoding, cancellationToken);
            }
        }
#endif
    }
}
