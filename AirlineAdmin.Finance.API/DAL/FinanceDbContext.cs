using AirlineAdmin.Finance.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AirlineAdmin.Finance.API.DAL;

public class FinanceDbContext(DbContextOptions<FinanceDbContext> options): DbContext(options)
{
    public DbSet<Transaction> Transactions { get; set; } = null!;
}