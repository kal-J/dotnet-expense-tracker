using api.DTOs;
using api.Models;
using api.Repositories;

namespace api.Services
{
    public interface ITransactionService
    {
        Task<IEnumerable<TransactionResponseDto>> GetAll(int userId);
        Task<TransactionResponseDto?> GetById(int id, int userId);
        Task<TransactionResponseDto> Create(int userId, CreateTransactionDto dto);
        Task<TransactionResponseDto> AddIncome(int userId, CreateTransactionDto dto);
        Task<TransactionResponseDto> AddExpense(int userId, CreateTransactionDto dto);
        Task<bool> Update(int id, int userId, UpdateTransactionDto dto);
        Task<bool> Delete(int id, int userId);
        Task<BalanceDto> GetBalance(int userId);
        Task<IEnumerable<string>> GetCategories(int userId);
        Task<IEnumerable<CategorySummaryDto>> GetExpensesSummary(int userId);
        Task<IEnumerable<CategorySummaryDto>> GetIncomeSummary(int userId);
    }

    public class TransactionService(ITransactionRepository repository) : ITransactionService
    {
        private readonly ITransactionRepository _repository = repository;

        public async Task<IEnumerable<TransactionResponseDto>> GetAll(int userId)
        {
            var transactions = await _repository.GetAllByUserId(userId);

            return transactions.Select(t => new TransactionResponseDto(
                t.Id, t.Amount, t.Description, t.Date, t.Category,
                t.Type, t.PaymentMethod, t.Notes, t.CreatedAt
            ));
        }

        public async Task<TransactionResponseDto?> GetById(int id, int userId)
        {
            var transaction = await _repository.GetById(id, userId);

            if (transaction == null)
            {
                return null;
            }

            return new TransactionResponseDto(
                transaction.Id, transaction.Amount, transaction.Description,
                transaction.Date, transaction.Category, transaction.Type,
                transaction.PaymentMethod, transaction.Notes, transaction.CreatedAt
            );
        }

        public async Task<TransactionResponseDto> Create(int userId, CreateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Description = dto.Description,
                Date = dto.Date,
                Category = dto.Category,
                Type = dto.Type,
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes
            };

            await _repository.Create(transaction);

            return new TransactionResponseDto(
                transaction.Id, transaction.Amount, transaction.Description,
                transaction.Date, transaction.Category, transaction.Type,
                transaction.PaymentMethod, transaction.Notes, transaction.CreatedAt
            );
        }

        public async Task<TransactionResponseDto> AddIncome(int userId, CreateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Description = dto.Description,
                Date = dto.Date,
                Category = dto.Category,
                Type = "Income",
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes
            };

            await _repository.Create(transaction);

            return new TransactionResponseDto(
                transaction.Id, transaction.Amount, transaction.Description,
                transaction.Date, transaction.Category, transaction.Type,
                transaction.PaymentMethod, transaction.Notes, transaction.CreatedAt
            );
        }

        public async Task<TransactionResponseDto> AddExpense(int userId, CreateTransactionDto dto)
        {
            var transaction = new Transaction
            {
                UserId = userId,
                Amount = dto.Amount,
                Description = dto.Description,
                Date = dto.Date,
                Category = dto.Category,
                Type = "Expense",
                PaymentMethod = dto.PaymentMethod,
                Notes = dto.Notes
            };

            await _repository.Create(transaction);

            return new TransactionResponseDto(
                transaction.Id, transaction.Amount, transaction.Description,
                transaction.Date, transaction.Category, transaction.Type,
                transaction.PaymentMethod, transaction.Notes, transaction.CreatedAt
            );
        }

        public async Task<bool> Update(int id, int userId, UpdateTransactionDto dto)
        {
            var transaction = await _repository.GetById(id, userId);

            if (transaction == null)
            {
                return false;
            }

            transaction.Amount = dto.Amount;
            transaction.Description = dto.Description;
            transaction.Date = dto.Date;
            transaction.Category = dto.Category;
            transaction.Type = dto.Type;
            transaction.PaymentMethod = dto.PaymentMethod;
            transaction.Notes = dto.Notes;

            await _repository.Update(transaction);

            return true;
        }

        public async Task<bool> Delete(int id, int userId)
        {
            var transaction = await _repository.GetById(id, userId);

            if (transaction == null)
            {
                return false;
            }

            await _repository.Delete(id, userId);

            return true;
        }

        public async Task<BalanceDto> GetBalance(int userId)
        {
            var totalIncome = await _repository.GetTotalIncome(userId);
            var totalExpenses = await _repository.GetTotalExpenses(userId);
            var balance = totalIncome - totalExpenses;

            return new BalanceDto(totalIncome, totalExpenses, balance);
        }

        public async Task<IEnumerable<string>> GetCategories(int userId)
        {
            return await _repository.GetCategories(userId);
        }

        public async Task<IEnumerable<CategorySummaryDto>> GetExpensesSummary(int userId)
        {
            var summary = await _repository.GetCategorySummary(userId, "Expense");

            return summary.Select(s => new CategorySummaryDto(s.Category, s.Total, s.Count));
        }

        public async Task<IEnumerable<CategorySummaryDto>> GetIncomeSummary(int userId)
        {
            var summary = await _repository.GetCategorySummary(userId, "Income");

            return summary.Select(s => new CategorySummaryDto(s.Category, s.Total, s.Count));
        }
    }
}

