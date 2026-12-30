using AirlineAdmin.Finance.API.DAL;
using AirlineAdmin.Finance.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Finance.API.Repositories;

public class TransactionRepository(FinanceDbContext dbContext) : ITransactionRepository
{
    public async Task<Transaction> GetTransactionByIdAsync(Guid id)
    {
        return await dbContext.Transactions
            .FirstAsync(t => t.Id.Equals(id));
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByAirlineId(Guid id, int limit = 50)
    {
        return await dbContext.Transactions
            .Where(t => t.AirlineId.Equals(id))
            .OrderByDescending(t => t.Id)
            .Take(limit)
            .ToListAsync();
    }

    public async Task<IEnumerable<Transaction>> GetTransactionsByAccountId(Guid id, int limit = 50)
    {
        throw new NotImplementedException();
    }

    public async Task SaveTransaction(Transaction transaction)
    {
        await dbContext.Transactions.AddAsync(transaction);
        await dbContext.SaveChangesAsync();
    }

    public async Task SaveTransactions(List<Transaction> transactions)
    {
        await dbContext.Transactions.AddRangeAsync(transactions);
        await dbContext.SaveChangesAsync();
    }

    public async Task UpdateTransaction(Guid id)
    {
        throw new NotImplementedException();
    }

    public async Task DeleteTransaction(Guid id)
    {
        throw new NotImplementedException();
    }
}