using AirlineAdmin.Finance.API.Models;
using AirlineAdmin.Finance.API.Repositories;

namespace AirlineAdmin.Finance.API.Services;

public class TransactionService(ITransactionRepository transactionRepository)
{
    
    public async Task<Transaction> GetTransactionByIdAsync(Guid id)
    {
        // TODO, needs exception handling
        return await transactionRepository.GetTransactionByIdAsync(id);
    }
    
    public async Task<IEnumerable<Transaction>> GetTransactionsByAirlineIdAsync(Guid airlineId,int limit)
    {
        // TODO, needs exception handling
        return await transactionRepository.GetTransactionsByAirlineId(airlineId,limit);
    }

    public async Task SaveTransaction(string title,int amount,Guid airlineId, Guid accountId,Guid userId)
    {
        var transaction = new Transaction
        {
            Title = title,
            Amount = amount,
            AirlineId = airlineId,
            AccountId = accountId,
            Userid = userId
        };
        await transactionRepository.SaveTransaction(transaction);
    }
}