using System.Threading;
using System.Threading.Tasks;

namespace EQXMedia.TxFileSystem.Abstractions
{
    internal interface IAsyncOperation
    {
        Task ExecuteAsync(CancellationToken cancellationToken = default);
    }
}
