using FinTrack.Api.Models;
using FinTrack.Api.Repositories.Interfaces;
using FinTrack.Api.Services.Interfaces;

namespace FinTrack.Api.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly ITransactionRepo _repo;
        public TransactionService(ITransactionRepo repo )
        {
            _repo = repo;
        }



      public  IList<Transaction> GetAll()
        {
            var res = _repo.GetAll();
            return res.ToList();
        }

    }
}
