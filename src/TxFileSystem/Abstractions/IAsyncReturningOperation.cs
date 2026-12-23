using System.Threading;
using System.Threading.Tasks;

namespace EQXMedia.TxFileSystem.Abstractions
{
    internal interface IAsyncReturningOperation<TReturn> : IOperation
    {
        Task<TReturn> ExecuteAsync(CancellationToken cancellationToken = default);
    }
}
