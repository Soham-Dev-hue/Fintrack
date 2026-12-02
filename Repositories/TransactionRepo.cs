using FinTrack.Api.Models;
using FinTrack.Api.Repositories.Interfaces;

namespace FinTrack.Api.Repositories
{
    public class TransactionRepo : ITransactionRepo
    {


        private readonly List<Transaction> transactions = new()
        {
            new Transaction
            {
                Id = 1,
                Description = "Monthly Salary",
                Amount = 50000m,
                Category = "Income",
                Status = "Failed"
            },
            new Transaction
            {
                Id = 2,
                Description = "Grocery Shopping",
                Amount = -2500m,
                Category = "Food",
                Status = "Success"
            },
            new Transaction
            {
                Id = 3,
                Description = "Electricity Bill",
                Amount = -1200m,
                Category = "Utilities",
                Status = "Success"
            }
        };

        public IEnumerable<Transaction>GetAll()
        {
            return transactions;
        }



    }
}
