using FinTrack.Api.Models;

namespace FinTrack.Api.Repositories.Interfaces
{
    public interface ITransactionRepo
    {
        IEnumerable<Transaction> GetAll();


    }
}
