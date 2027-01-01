using AirlineAdmin.Finance.API.Models;

namespace AirlineAdmin.Finance.API.Repositories;

public interface ITransactionRepository
{

    /// <summary>
    /// Gets a transaction by its id asynchronously.
    /// </summary>
    /// <param name="id">the id of the transaction</param>
    /// <returns>A <see cref="Transaction"/> object</returns>
    /// <exception cref="ArgumentNullException">Thrown if no transaction with the supplied id was found</exception>
    public Task<Transaction> GetTransactionByIdAsync(Guid id);
    
    /// <summary>
    /// Gets the most recent transaction by airline id
    /// </summary>
    /// <param name="id">The id of the airline</param>
    /// <param name="limit">how many transactions to fetch</param>
    /// <returns>A list of <see cref="Transaction"/> objects, sorted by recency.</returns>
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