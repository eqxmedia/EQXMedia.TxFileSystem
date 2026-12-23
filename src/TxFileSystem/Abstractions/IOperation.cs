using global::EQXMedia.TxFileSystem.Operations;

namespace EQXMedia.TxFileSystem.Abstractions
{
    internal interface IOperation
    {
        OperationType OperationType { get; }

        void Journalize(IOperation operation);
    }
}
