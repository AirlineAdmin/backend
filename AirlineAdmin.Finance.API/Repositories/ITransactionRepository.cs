using AirlineAdmin.Finance.API.Models;

namespace AirlineAdmin.Finance.API.Repositories;

public interface ITransactionRepository
{

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task<Transaction> GetTransactionByIdAsync(Guid id);
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="limit"></param>
    /// <returns></returns>
    public Task<IEnumerable<Transaction>> GetTransactionsByAirlineId(Guid id, int limit = 50);
    
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="limit"></param>
    /// <returns></returns>
    public Task<IEnumerable<Transaction>> GetTransactionsByAccountId(Guid id, int limit = 50);

   
    /// <summary>
    /// 
    /// </summary>
    /// <param name="transaction">the transaction to save</param>
    /// <returns></returns>
    public Task SaveTransaction(Transaction transaction);
    
    /// <summary>
    /// Saves a list of transactions to the database
    /// </summary>
    /// <param name="transactions">the list of transactions to save</param>
    /// <returns></returns>
    public Task SaveTransactions(List<Transaction> transactions);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task UpdateTransaction(Guid id);
    
    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public Task DeleteTransaction(Guid id);
}