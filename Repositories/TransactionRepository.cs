using Microsoft.EntityFrameworkCore;
using api.Data;
using api.Models;

namespace api.Repositories
{
    public interface ITransactionRepository
    {
        Task<IEnumerable<Transaction>> GetAllByUserId(int userId);
        Task<Transaction?> GetById(int id, int userId);
        Task<Transaction> Create(Transaction transaction);
        Task Update(Transaction transaction);
        Task Delete(int id, int userId);
        Task<decimal> GetTotalIncome(int userId);
        Task<decimal> GetTotalExpenses(int userId);
        Task<IEnumerable<string>> GetCategories(int userId);
        Task<IEnumerable<(string Category, decimal Total, int Count)>> GetCategorySummary(int userId, string type);
    }

    public class TransactionRepository(ApplicationDbContext context) : ITransactionRepository
    {
        private readonly ApplicationDbContext _context = context;

        public async Task<IEnumerable<Transaction>> GetAllByUserId(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.Date)
                .ToListAsync();
        }

        public async Task<Transaction?> GetById(int id, int userId)
        {
            return await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task<Transaction> Create(Transaction transaction)
        {
            transaction.CreatedAt = DateTime.UtcNow;
            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();
            return transaction;
        }

        public async Task Update(Transaction transaction)
        {
            transaction.UpdatedAt = DateTime.UtcNow;
            _context.Entry(transaction).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id, int userId)
        {
            var transaction = await GetById(id, userId);
            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<decimal> GetTotalIncome(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId && t.Type == "Income")
                .SumAsync(t => t.Amount);
        }

        public async Task<decimal> GetTotalExpenses(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId && t.Type == "Expense")
                .SumAsync(t => t.Amount);
        }

        public async Task<IEnumerable<string>> GetCategories(int userId)
        {
            return await _context.Transactions
                .Where(t => t.UserId == userId)
                .Select(t => t.Category)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
        }

        public async Task<IEnumerable<(string Category, decimal Total, int Count)>> GetCategorySummary(int userId, string type)
        {
            var results = await _context.Transactions
                .Where(t => t.UserId == userId && t.Type == type)
                .GroupBy(t => t.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(t => t.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Total)
                .ToListAsync();

            return results.Select(r => (r.Category, r.Total, r.Count));
        }
    }
}