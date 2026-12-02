using FinTrack.Api.Models;

namespace FinTrack.Api.Services.Interfaces
{
    public interface ITransactionService
    {
        IList<Transaction> GetAll();
    }
}
