using Microsoft.AspNetCore.Mvc;
using FinTrack.Api.Models;
using FinTrack.Api.Repositories.Interfaces;
using FinTrack.Api.Services.Interfaces;
using FinTrack.Api.Helpers;

namespace FinTrack.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionsController : ControllerBase
    {

        private readonly ITransactionService _service;
        public TransactionsController(ITransactionService service)
        {
            _service = service;
        }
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

        // GET /api/transactions
        [HttpGet]
        public IActionResult GetAllTransactions()
        {
            return Ok(transactions);
        }

        // GET /api/transactions/10
        // FromRoute
        [HttpGet("{id}")]
        public IActionResult GetTransactionById([FromRoute] int id)
        {
            var transaction = transactions.FirstOrDefault(t => t.Id == id);

            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        // GET /api/transactions?status=Success
        // FromQuery
        [HttpGet("filter")]
        public IActionResult GetTransactionByStatus([FromQuery] string status)
        {
            var filteredTransactions =
                transactions.Where(t => t.Status.Equals(
                    status,
                    StringComparison.OrdinalIgnoreCase));

            return Ok(filteredTransactions);
        }

        // POST /api/transactions
        // FromBody
        [HttpPost]
        public IActionResult CreateTransaction([FromBody] Transaction transaction)
        {
            transactions.Add(transaction);

            return CreatedAtAction(
                nameof(GetTransactionById),
                new { id = transaction.Id },
                transaction);
        }

        // GET /api/transactions/client
        // FromHeader
        [HttpGet("client")]
        public IActionResult GetClientTransactions(
            [FromHeader(Name = "Client-Id")] string clientId)
        {
            return Ok(new
            {
                ClientId = clientId,
                Message = "Transactions fetched successfully",
                Data = transactions
            });
        }

        // GET /api/transactions/search?status=Success&pageNumber=1&pageSize=2
        // FromQuery
        [HttpGet("search")]
        public IActionResult SearchTransactions([FromQuery] TransactionQuery query)
        {
            var result = transactions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Status))
            {
                result = result.Where(t =>
                    t.Status.Equals(
                        query.Status,
                        StringComparison.OrdinalIgnoreCase));
            }

            var pagedResult = result
                .Skip((query.PageNumber - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToList();

            return Ok(new
            {
                PageNumber = query.PageNumber,
                PageSize = query.PageSize,
                TotalRecords = result.Count(),
                Data = pagedResult
            });
        }
        [HttpPost]
        public IActionResult CreateTransaction([FromBody] CreateTransactionRequest request)
        {
            int newId = transactions.Any()
                ? transactions.Max(t => t.Id) + 1
                : 1;

            Transaction t = new Transaction
            {
                Id = newId,
                Status = request.Status,
                Amount = request.Amount,
                Category = request.Category,
                Description = request.Description
            };

            transactions.Add(t);

            return CreatedAtAction(nameof(GetTransactionById),
                                   new { id = t.Id },
                                   t);
        }
        public ApiResponseClass<IList<Transaction>>GetAll()
        {

            var finalResponse = new ApiResponseClass<IList<Transaction>>(false,null,"500");
            try
            {
                var res = _service.GetAll();
                if (res!=null)
                {
                    finalResponse.Success = true;
                    finalResponse.Data = res;
                    finalResponse.Status = "200";
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
            return finalResponse;


        }


    }
}