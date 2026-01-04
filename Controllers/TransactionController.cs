using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using api.DTOs;
using api.Services;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TransactionController(ITransactionService service) : ControllerBase
    {
        private readonly ITransactionService _service = service;

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TransactionResponseDto>>> GetTransactions()
        {
            var transactions = await _service.GetAll(GetUserId());
            return Ok(transactions);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransactionResponseDto>> GetTransaction(int id)
        {
            var transaction = await _service.GetById(id, GetUserId());

            if (transaction == null)
            {
                return NotFound();
            }

            return Ok(transaction);
        }

        [HttpPost]
        public async Task<ActionResult<TransactionResponseDto>> CreateTransaction(CreateTransactionDto dto)
        {
            var transaction = await _service.Create(GetUserId(), dto);
            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
        }

        [HttpPost("income")]
        public async Task<ActionResult<TransactionResponseDto>> AddIncome(CreateTransactionDto dto)
        {
            var transaction = await _service.AddIncome(GetUserId(), dto);
            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
        }

        [HttpPost("expense")]
        public async Task<ActionResult<TransactionResponseDto>> AddExpense(CreateTransactionDto dto)
        {
            var transaction = await _service.AddExpense(GetUserId(), dto);
            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(int id, UpdateTransactionDto dto)
        {
            var success = await _service.Update(id, GetUserId(), dto);

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(int id)
        {
            var success = await _service.Delete(id, GetUserId());

            if (!success)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("balance")]
        public async Task<ActionResult<BalanceDto>> GetBalance()
        {
            var balance = await _service.GetBalance(GetUserId());
            return Ok(balance);
        }

        [HttpGet("categories")]
        public async Task<ActionResult<IEnumerable<string>>> GetCategories()
        {
            var categories = await _service.GetCategories(GetUserId());
            return Ok(categories);
        }

        [HttpGet("summary/expenses")]
        public async Task<ActionResult<IEnumerable<CategorySummaryDto>>> GetExpensesSummary()
        {
            var summary = await _service.GetExpensesSummary(GetUserId());
            return Ok(summary);
        }

        [HttpGet("summary/income")]
        public async Task<ActionResult<IEnumerable<CategorySummaryDto>>> GetIncomeSummary()
        {
            var summary = await _service.GetIncomeSummary(GetUserId());
            return Ok(summary);
        }
    }
}
