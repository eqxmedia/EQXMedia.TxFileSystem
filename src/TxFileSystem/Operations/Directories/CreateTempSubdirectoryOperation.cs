using global::EQXMedia.TxFileSystem.Abstractions;
using System.IO.Abstractions;

#if NET7_0_OR_GREATER
namespace EQXMedia.TxFileSystem.Operations.Directories
{
    internal sealed class CreateTempSubdirectoryOperation : DirectoryOperation, IReturningOperation<IDirectoryInfo>
    {
        private readonly string _prefix;
        private string _createdPath;

        public CreateTempSubdirectoryOperation(TxDirectory directory, string prefix = null)
            : base(directory)
        {
            _prefix = prefix;
        }

        public override OperationType OperationType => OperationType.Create;

        public IDirectoryInfo Execute()
        {
            Journalize(this);

            var directoryInfo = _directory.TxFileSystem.FileSystem.Directory.CreateTempSubdirectory(_prefix);
            _createdPath = directoryInfo.FullName;

            return directoryInfo;
        }

        public override void Restore()
        {
            if (_createdPath != null && _directory.TxFileSystem.FileSystem.Directory.Exists(_createdPath))
            {
                new DeleteOperation(_directory, _createdPath, recursive: true).Execute();
            }

            Delete();
        }
    }
}
#endif
